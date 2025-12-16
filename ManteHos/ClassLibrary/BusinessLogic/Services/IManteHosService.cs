using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManteHos.Entities;


namespace ManteHos.Services
{
    public interface IManteHosService
    {
        void RemoveAllData();
        void Commit();

        // Necesario para la inicialización de la BD
        void DBInitialization();

        //
        // A partir de aquí los necesarios para los CU solicitados
        //
        void Login(string userName, string password);//implemented in mantehosservice.cs
        void Logout();

        string GetLoggedRole();

        string GetLoggedName();

        void ReportIncident(string department, string description, Employee reporter);

        //returns incidents that are created and waiting for a Head to review them, current user must be a Head
        IEnumerable<Incident> GetIncidentsPendingReview();

        IEnumerable<Area> GetAllAreas();

        //accepts incident by assigning area and priority and then marks it as accepted
        //id of incident to accept, name of area to assign, priority to assign
        void AcceptIncident(int incidentId, string areaName, Priority priority);

        //rejects an incident with reason
        //id of incident to reject, reason for rejection
        void RejectIncident(int incidentId, string rejectionReason);
        Employee GetLoggedEmployee();

        ICollection<WorkOrder> GetOperatorOpenWorkOrders();
        WorkOrder GetWorkOrder(int woID);


        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 2: Gets incidents associated to the Master's area that are not closed (not Completed and not Rejected)
        /// </summary>
        IEnumerable<Incident> AssignWorkOrder_Step2_GetIncidents();

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 4: Gets information about an incident, including work order, assigned operators and available operators
        /// </summary>
        /// <param name="incidentId">The incident ID</param>
        AssignWorkOrder_Info AssignWorkOrder_Step4_GetInfo(int incidentId);

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 4: Creates a new work order for an incident if it doesn't exist
        /// </summary>
        /// <param name="incidentId">The incident ID</param>
        void AssignWorkOrder_Step4_CreateWorkOrder(int incidentId);

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 5: Removes an operator from a work order
        /// </summary>
        /// <param name="incidentId">The incident ID</param>
        /// <param name="operatorId">The operator ID to remove</param>
        void AssignWorkOrder_Step5_RemoveOperator(int incidentId, string operatorId);

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 6: Assigns an operator to a work order
        /// </summary>
        /// <param name="incidentId">The incident ID</param>
        /// <param name="operatorId">The operator ID to add</param>
        void AssignWorkOrder_Step6_AssignOperator(int incidentId, string operatorId);

        /// <summary>
        /// Use Case: Assign Work Order
        /// Step 7: Completes a work order for an incident
        /// </summary>
        /// <param name="incidentId">The incident ID</param>
        void AssignWorkOrder_Step7_CompleteWorkOrder(int incidentId);

    }
}
