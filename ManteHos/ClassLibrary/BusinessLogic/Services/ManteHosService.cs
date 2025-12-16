using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

using ManteHos.Entities;
using ManteHos.Persistence;
using ManteHos.Security;


namespace ManteHos.Services
{
    public class ManteHosService : IManteHosService
    {
        private readonly IDAL dal;
        //private Employee currentEmployee;

        public ManteHosService(IDAL dal)
        {
            this.dal = dal;
        }

        /// <summary>
        /// Borra todos los datos de la BD
        /// </summary>
        public void RemoveAllData()
        {
            dal.RemoveAllData();
        }

        /// <summary>
        /// Salva todos los cambios que haya habido en el contexto de la aplicación desde la última vez que se hizo Commit
        /// </summary>
        public void Commit()
        {
            dal.Commit();
        }

        /// <summary>
        /// Inicializa los datos para que haya ciertos datos para poder usarlos luego
        /// </summary>
        public void DBInitialization()
        {
            RemoveAllData();

            // Dar de alta ciertos datos relevantes para el sistema
            Head head = new Head("Ibañez", "h1", PasswordHelper.Hash("h1"));
            AddPerson(head);
            Master tfmotu = new Master("Bárcenas", "m1", PasswordHelper.Hash("m1"));
            AddPerson(tfmotu);
            Master master2 = new Master("He-Man", "m2", PasswordHelper.Hash("m2"));
            AddPerson(master2);
            Master master3 = new Master("Picasso", "m3", PasswordHelper.Hash("m3"));
            AddPerson(master3);
            Operator op1 = new Operator("Pepe Gotera", "o1", PasswordHelper.Hash("o1"), Shift.Morning); //enum shift not defined
            AddPerson(op1);
            Operator op2 = new Operator("Otilio", "o2", PasswordHelper.Hash("o2"), Shift.Morning);
            AddPerson(op2);
            Operator op3 = new Operator("Rompetechos", "o3", PasswordHelper.Hash("o3"), Shift.Night);
            AddPerson(op3);

            Employee empleado1 = new Employee("Sacarino", "e1", PasswordHelper.Hash("e1"));
            AddPerson(empleado1);
            Employee empleado2 = new Employee("Pepe García", "e2", PasswordHelper.Hash("e2"));
            AddPerson(empleado2);
            Employee e1 = new Employee("Lionel Messi", "messi", PasswordHelper.Hash("miami123"));
            AddPerson(e1);

            Area a1 = new Area("Mecánica", tfmotu);
            AddArea(a1);
            Area a2 = new Area("Electricidad", master2);
            AddArea(a2);
            Area a3 = new Area("Pintura", master3);
            AddArea(a3);


            //Incidents + WorkOrders
            Incident i1 = new Incident("Cardiology", "broken table", DateTime.Now, e1);
            dal.Insert<Incident>(i1);
            dal.Commit();

            Incident i2 = new Incident("Neurology", "issues with MRI", DateTime.Now, e1);
            dal.Insert<Incident>(i2);
            dal.Commit();

            WorkOrder o1 = new WorkOrder(DateTime.Now, i1);
            dal.Insert<WorkOrder>(o1);
            dal.Commit();

            Part p1 = new Part("Esc50", 5, "Placa de escayola para techo", 1, "Placa de 50x30cms", 5);
            AddPart(p1);
            Part p2 = new Part("TM8", 3000, "Tornillo métrica 8", 100, "Tornillo", 0.01F);
            AddPart(p2);
            Part p3 = new Part("ClimaEst", 4, "Cristal Climalit de ventana estándar", 0, "Cristal 75x100cms", 200);
            AddPart(p3);

            Part p4 = new Part("1234abcd", 1, "Light bulb", 1, "pieces", 8);
            dal.Insert<Part>(p4);
            dal.Commit();

            Part p5 = new Part("345", 5, "Ceiling tiles", 4, "pieces", 20);
            dal.Insert<Part>(p5);
            dal.Commit();

            UsedPart up1 = new UsedPart(2, p2);
            dal.Insert<UsedPart>(up1);
            dal.Commit();

            //need to make this populated

            //WorkOrder w1 = new WorkOrder(new DateTime(2025, 11, 5), new Incident());
            //w1.AddOperator(op1);
            //dal.Insert<WorkOrder>(w1);


            Commit();

        }

        public void AddPerson(Employee person)
        {
            // Restricción: No puede haber dos personas con el mismo Id
            if (dal.GetById<Employee>(person.Id) == null)
            {
                dal.Insert<Employee>(person);
                dal.Commit();
            }
            else throw new ServiceException("Person with Id " + person.Id + " already exists.");
        }

        public void AddArea(Area area)
        {
            // Restricción: No puede haber dos áreas con el mismo Nombre
            if (!dal.GetWhere<Area>(x => x.Name == area.Name).Any())
            {
                dal.Insert<Area>(area);
                dal.Commit();
            }
            else throw new ServiceException("Area with Name " + area.Name + " already exists.");
        }

        public void AddPart(Part part)
        {
            // Restricción: No puede haber dos piezas con la misma descripción
            if (!dal.GetWhere<Part>(x => x.Description == part.Description).Any())
            {
                dal.Insert<Part>(part);
                dal.Commit();
            }
            else throw new ServiceException("Part with Description " + part.Description + " already exists.");
        }

        //
        // Resto de metodos necesarios para el servicio
        //


        private Employee Logged { get; set; } //in class this is also supposed to be virtual, but an error says private can not be virtual
        //public void Login(string userID, string password)

        //private Employee currentEmployee;
        public void Login(string userID, string password)

        {
            if (string.IsNullOrWhiteSpace(userID)) throw new ServiceException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(password)) throw new ServiceException("Password cannot be empty.");

            Employee employee = dal.GetById<Employee>(userID); 
            //Get Employee with the entered userName (ID) from DB. If userName does not exist, GetById will return null

            if (employee == null) throw new ServiceException("User name does not exist!"); 
            //Check if the userName exists

            if(!VerifyPassword(password, employee.Password)) throw new ServiceException("Password invalid");
            //Compares the entered password with employee.Password from DB (hashed)

            //If all of this ^^ succeed/ is not true:
            Logged = employee;
            //Session for this Employee is created. Saved in the memory who is currently logged in.

            Console.WriteLine($"Login successful! Welcome {employee.FullName}"); //only for testing

        }

        private bool VerifyPassword (string enteredPassword, string storedHash_password)
        {
            var enteredHash = PasswordHelper.Hash(enteredPassword);
            //Compare the hash values and return a boolean
            return enteredHash == storedHash_password;
        }

        public void Logout()
        {
            Logged = null;
            Console.WriteLine("Session closed successfully.");
        }

        public string GetLoggedRole()
        {
            if (Logged == null) return null;
            return Logged.GetType().Name;
        }

        public string GetLoggedName()
        {
            return Logged.FullName;
        }


        private void EnsureLoggedIn()
        {
            if (Logged == null)
                throw new ServiceException("No employee is currently logged in");
        }

        private Head EnsureHeadLoggedIn()
        {
            EnsureLoggedIn();

            Head head = Logged as Head;
            if (head == null)
                throw new ServiceException("Only a Head can perform this operation");

            return head;
        }
        
        //method to access logged employee because logged is private in service
        public Employee GetLoggedEmployee()
        {
            if (Logged == null)
                throw new ServiceException("No employee is currently logged in");

            return Logged;
            
        }

        public void ReportIncident(string department, string description, Employee reporter)
        {
            //Checking if the required information is provided
            if (reporter == null) throw new ServiceException("Reporter cannot be null");
            if (Logged == null) throw new ServiceException("No employee is currently logged in");
            if (string.IsNullOrWhiteSpace(description)) throw new ServiceException("Description must be provided");
            if (string.IsNullOrWhiteSpace(department)) throw new ServiceException("Department must be provided");

            //Creates a new incident
            Incident incident = new Incident(department, description, DateTime.Now, reporter);

            //Stores incident in DB
            dal.Insert(incident);
            dal.Commit();
        }

        /*
        public IEnumerable<WorkOrder> GetWorkOrderForCurrentOperator()
        {
            if (Logged == null) throw new ServiceException("No Operator is currently logged in.");
            if (!(Logged is Operator currentOperator)) throw new ServiceException("Only Operators can view work orders.");
            return dal.GetWhere<WorkOrder>(currentWO => currentWO.EndDate == null && currentWO.Operators.Any(o => o.Id == currentOperator.Id));
        }
        
        public WorkOrder GetWorkOrderDetails(int id)
        {
            WorkOrder workOrder = dal.GetById<WorkOrder>(id);
            if (workOrder == null) throw new ServiceException("Work order not found");
            return workOrder;
        }
        public void CloseWorkOrder(int workOrderId, string report, DateTime? date = null)
        {
            if (!(Logged is Operator currentOperator))
                throw new ServiceException("Only operators can close work orders.");

            WorkOrder workOrder = dal.GetById<WorkOrder>(workOrderId);

            if (workOrder == null)
                throw new ServiceException("Work order not found.");

            //"This work order is not assigned to the logged operator."

            //"Cannot close work order because pending parts remain."

            //Close it
            workOrder.EndDate = date ?? DateTime.Now;
            workOrder.RepairReport = report;

            dal.Commit();
        }
        */

        public ICollection<WorkOrder> GetOperatorOpenWorkOrders()
        {
            if (Logged is Operator)
            {
                return ((Operator)Logged).GetOpenWorkOrders();
                //Can't use return below because does not delegate
                //return dal.GetWhere<WorkOrder>(w => w.EndDate == null && w.Operators.Any(operato => operato.Id == Logged.Id)).ToList();
            }
            throw new ServiceException("Only Operators can open work orders");
            //need to add an exception if no work orders
        }

        public WorkOrder GetWorkOrder(int woID)
        {
            WorkOrder wo = dal.GetById<WorkOrder>(woID);
            if(wo == null)
            {
                throw new ServiceException("Work order not found");
            }
            if(wo.EndDate != null)
            {
                throw new ServiceException("Work order is already closed");
            }
            if(!wo.Operators.Any<Operator>(operato => operato.Id == Logged.Id))
            {
                throw new ServiceException("You are not an operator on this work oder");
            }
            return wo;
             
        }

        public IEnumerable<Incident> GetIncidentsPendingReview()
        {
            //only head can review incidents
            EnsureHeadLoggedIn();

            //incidents waiting for review are in created status 
            return dal.GetWhere<Incident>(i => i.Status == Status.Created);
        }

        public IEnumerable<Area> GetAllAreas()
        {
            return dal.GetAll<Area>();
        }

        public void AcceptIncident(int incidentId, string areaName, Priority priority)
        {
            EnsureHeadLoggedIn();

            if (string.IsNullOrWhiteSpace(areaName))
                throw new ServiceException("Area must be provided.");

            //find the incident
            Incident incident = dal.GetById<Incident>(incidentId);
            if (incident == null)
                throw new ServiceException("Incident does not exist");

            //only incidents in 'created' status can be reviewed
            if (incident.Status != Status.Created)
                throw new ServiceException("Only incidents with status 'Created' can be reviewed.");

            //find area by name
            Area area = dal.GetWhere<Area>(a => a.Name == areaName).FirstOrDefault();

            //if area doesnt exist throw error
            if (area == null)
                throw new ServiceException("Area with Name " + areaName + " does not exist.");

            //record area, priority and acceptance
            incident.Area = area;
            incident.Priority = priority;
            incident.Status = Status.Accepted;
            incident.RejectionReason = null; //clear any previous reason

            dal.Commit();
        }

        public void RejectIncident(int incidentId, string rejectionReason)
        {
            EnsureHeadLoggedIn();

            if (string.IsNullOrWhiteSpace(rejectionReason))
                throw new ServiceException("Rejection reason must be provided.");

            //find incident
            Incident incident = dal.GetById<Incident>(incidentId);
            if (incident == null)
                throw new ServiceException("Incident does not exist.");

            if (incident.Status != Status.Created)
                throw new ServiceException("Only incidents with status 'Created' can be reviewed.");

            //set rejection data
            incident.Status = Status.Rejected;
            incident.RejectionReason = rejectionReason;
            incident.Area = null;

            dal.Commit();
        }

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 2: Gets incidents associated to the Master's area that are not closed (not Completed and not Rejected)
        /// </summary>
        public IEnumerable<Incident> AssignWorkOrder_Step2_GetIncidents()
        {
            if (Logged == null) throw new ServiceException("No employee is currently logged in");
            if (!(Logged is Master)) throw new ServiceException("Only masters can assign work orders");

            Master master = (Master)Logged;
            if (master.Area == null) throw new ServiceException("Master must be assigned to an area");

            // Get incidents for the master's area that are not closed (not Completed, not Rejected, not Created)
            // If there is an incidence the Head decides if the incident is Accepted or Rejected, so for the Created status the Head is responsible
            // This includes Accepted, InProgress, and Pending statuses
            var incidents = dal.GetWhere<Incident>(inc =>
                inc.Area != null &&
                inc.Area.Id == master.Area.Id &&
                inc.Status != Status.Completed &&
                inc.Status != Status.Rejected &&
                inc.Status != Status.Created);

            return incidents;
        }

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 4: Gets information about an incident, including work order, assigned operators and available operators
        /// </summary>
        /// <param name="incidentId">The incident ID</param>
        public AssignWorkOrder_Info AssignWorkOrder_Step4_GetInfo(int incidentId)
        {
            if (Logged == null) throw new ServiceException("No employee is currently logged in");
            if (!(Logged is Master)) throw new ServiceException("Only masters can view work order information");

            Master master = (Master)Logged;
            Incident incident = dal.GetById<Incident>(incidentId);

            if (incident == null) throw new ServiceException("Incident not found");
            if (incident.Area == null || incident.Area.Id != master.Area.Id)
                throw new ServiceException("Incident does not belong to master's area");

            WorkOrder workOrder = incident.WorkOrder;

            // Get all operators that can be assigned (all operators except those already assigned to the work order)
            var allOperators = dal.GetAll<Operator>().ToList();
            var assignedOperators = workOrder?.Operators?.ToList() ?? new List<Operator>();
            var availableOperators = allOperators.Where(op => !assignedOperators.Contains(op)).ToList();

            return new AssignWorkOrder_Info
            {
                Incident = incident,
                WorkOrder = workOrder,
                AssignedOperators = assignedOperators,
                AvailableOperators = availableOperators
            };
        }

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 4: Creates a new work order for an incident if it doesn't exist
        /// </summary>
        /// <param name="incidentId">The incident ID</param>
        public void AssignWorkOrder_Step4_CreateWorkOrder(int incidentId)
        {
            if (Logged == null) throw new ServiceException("No employee is currently logged in");
            if (!(Logged is Master)) throw new ServiceException("Only masters can create work orders");

            Master master = (Master)Logged;
            Incident incident = dal.GetById<Incident>(incidentId);

            if (incident == null) throw new ServiceException("Incident not found");
            if (incident.Area == null || incident.Area.Id != master.Area.Id)
                throw new ServiceException("Incident does not belong to master's area");
            if (incident.WorkOrder != null)
                throw new ServiceException("Work order already exists for this incident");

            WorkOrder workOrder = new WorkOrder(DateTime.Now, incident);
            dal.Insert(workOrder);
            dal.Commit();
        }

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 5: Removes an operator from a work order
        /// </summary>
        /// <param name="incidentId">The incident ID</param>
        /// <param name="operatorId">The operator ID to remove</param>
        public void AssignWorkOrder_Step5_RemoveOperator(int incidentId, string operatorId)
        {
            if (Logged == null) throw new ServiceException("No employee is currently logged in");
            if (!(Logged is Master)) throw new ServiceException("Only masters can remove operators");

            Master master = (Master)Logged;
            Incident incident = dal.GetById<Incident>(incidentId);

            if (incident == null) throw new ServiceException("Incident not found");
            if (incident.Area == null || incident.Area.Id != master.Area.Id)
                throw new ServiceException("Incident does not belong to master's area");

            WorkOrder workOrder = incident.WorkOrder;
            if (workOrder == null) throw new ServiceException("No work order found for this incident");

            Operator operatorToRemove = dal.GetById<Operator>(operatorId);
            if (operatorToRemove == null) throw new ServiceException("Operator not found");

            // Check if operator is assigned to the work order
            if (!workOrder.Operators.Contains(operatorToRemove)) throw new ServiceException("Operator is not assigned to this work order");

            workOrder.RemoveOperator(operatorToRemove);
            dal.Commit();
        }

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 6: Assigns an operator to a work order
        /// </summary>
        /// <param name="incidentId">The incident ID</param>
        /// <param name="operatorId">The operator ID to add</param>
        public void AssignWorkOrder_Step6_AssignOperator(int incidentId, string operatorId)
        {
            if (Logged == null) throw new ServiceException("No employee is currently logged in");
            if (!(Logged is Master)) throw new ServiceException("Only masters can assign work orders");

            Master master = (Master)Logged;
            Incident incident = dal.GetById<Incident>(incidentId);

            if (incident == null) throw new ServiceException("Incident not found");
            if (incident.Area == null || incident.Area.Id != master.Area.Id)
                throw new ServiceException("Incident does not belong to master's area");

            WorkOrder workOrder = incident.WorkOrder;
            if (workOrder == null) throw new ServiceException("No work order found for this incident");

            Operator operatorToAssign = dal.GetById<Operator>(operatorId);
            if (operatorToAssign == null) throw new ServiceException("Operator not found");

            // Check if operator is already assigned, if so: "Step 6: system displays an error message"
            if (workOrder.Operators.Contains(operatorToAssign)) throw new ServiceException("Operator is already assigned to this work order");

            // Add operator to work order
            workOrder.AddOperator(operatorToAssign);

            dal.Commit();
        }

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 7: Completes a work order for an incident
        /// </summary>
        public void AssignWorkOrder_Step7_CompleteWorkOrder(int incidentId)
        {
            if (Logged == null) throw new ServiceException("No employee is currently logged in");
            if (!(Logged is Master)) throw new ServiceException("Only masters can complete work orders");

            Master master = (Master)Logged;
            Incident incident = dal.GetById<Incident>(incidentId);

            if (incident == null) throw new ServiceException("Incident not found");
            if (incident.Area == null || incident.Area.Id != master.Area.Id)
                throw new ServiceException("Incident does not belong to master's area");

            WorkOrder workOrder = incident.WorkOrder;
            if (workOrder == null) throw new ServiceException("Work order does not exist for this incident");

            // Mark work order as completed
            workOrder.EndDate = DateTime.Now;
            incident.Status = Status.Completed;

            dal.Commit();
        }
    }

    /// <summary>
    /// Use Case: Assign Work Order
    /// Helper class to return work order information
    /// </summary>
    public class AssignWorkOrder_Info
    {
        public Incident Incident { get; set; }
        public WorkOrder WorkOrder { get; set; }
        public List<Operator> AssignedOperators { get; set; }
        public List<Operator> AvailableOperators { get; set; }
    }
}
