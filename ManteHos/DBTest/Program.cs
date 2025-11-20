using ManteHos.Entities;
using ManteHos.Persistence;
using ManteHos.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ManteHos.Security;

namespace DBTest
{
    class Program
    {
        static void Main(string[] args)
        {

            try
            {
                new Program();
            }
            catch (Exception e)
            {
                printError(e);
            }
            Console.WriteLine("\nPulse una tecla para salir");

            //testing Login Funktion
            ManteHosService s1 = new ManteHosService(new EntityFrameworkDAL(new ManteHosDbContext()));

            Console.WriteLine("Enter Username: ...");
            string userName =Console.ReadLine();
            Console.WriteLine("Enter Password: ...");
            string passwd = Console.ReadLine();

            s1.Login(userName, passwd);
        }

        static void printError(Exception e)
        {
            while (e != null)
            {
                if (e is DbEntityValidationException)
                {
                    DbEntityValidationException dbe = (DbEntityValidationException)e;

                    foreach (var eve in dbe.EntityValidationErrors)
                    {
                        Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                            eve.Entry.Entity.GetType().Name, eve.Entry.State);
                        foreach (var ve in eve.ValidationErrors)
                        {
                            Console.WriteLine("- Property: \"{0}\", Value: \"{1}\", Error: \"{2}\"",
                                ve.PropertyName,
                                eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName),
                                ve.ErrorMessage);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("ERROR: " + e.Message);
                }
                e = e.InnerException;
            }
        }


        Program()
        {
            IDAL dal = new EntityFrameworkDAL(new ManteHosDbContext());

            CreateSampleDB(dal);
            PrintSampleDB(dal);
        }


        private void CreateSampleDB(IDAL dal)
        {
            dal.RemoveAllData();

            Console.WriteLine("CREANDO LOS DATOS Y ALMACENANDOLOS EN LA BD");
            Console.WriteLine("===========================================");

            Console.WriteLine("\n// CREACIÓN DE PERSONAS");
            //public Course(string descr, string name)

            Head head = new Head("Ibañez", "h1", "h1");
            dal.Insert<Head>(head);
            dal.Commit();

            Master tfmotu = new Master("Bárcenas", "m1", "m1");
            dal.Insert<Master>(tfmotu);
            dal.Commit();

            Master master2 = new Master("He-Man", "m2", "m2");
            dal.Insert<Master>(master2);
            dal.Commit();

            Operator op1 = new Operator("Pepe Gotera", "o1", PasswordHelper.Hash("o1"), Shift.Morning);
            dal.Insert<Operator>(op1);
            dal.Commit();

            Employee empleado1 = new Employee("Sacarino", "e2", PasswordHelper.Hash("e2")); //hash password to test Login()
            dal.Insert<Employee>(empleado1);
            dal.Commit();

            //
            // Populate here the rest of the database
            //

            Master master1 = new Master("Fermin Lopez", "F.Lopez", PasswordHelper.Hash("barca123"));
            dal.Insert<Master>(master1);
            dal.Commit();

            Area a1 = new Area("Room1", master1);
            dal.Insert<Area>(a1);
            dal.Commit();

            Area a2 = new Area("Room2", master2);
            dal.Insert<Area>(a2);
            dal.Commit();

            Head h1 = new Head("Leon Goretzka", "leon", PasswordHelper.Hash("bayern123"));
            dal.Insert<Head>(h1);
            dal.Commit();

            Employee e1 = new Employee("Lionel Messi", "messi", PasswordHelper.Hash("miami123"));
            dal.Insert<Employee>(e1);
            dal.Commit();

            Incident i1 = new Incident("Cardiology", "broken table", DateTime.Now, e1);
            dal.Insert<Incident>(i1);
            dal.Commit();

            Incident i2 = new Incident("Neurology", "issues with MRI", DateTime.Now, e1);
            dal.Insert<Incident>(i2);
            dal.Commit();

            WorkOrder o1 = new WorkOrder(DateTime.Now, i1);
            dal.Insert<WorkOrder>(o1);
            dal.Commit();

            Part p1 = new Part("1234abcd", 1, "Light bulb", 1, "pieces", 8);
            dal.Insert<Part>(p1);
            dal.Commit();

            Part p2 = new Part("345", 5, "Ceiling tiles", 4, "pieces", 20);
            dal.Insert<Part>(p2);
            dal.Commit();

            UsedPart up1 = new UsedPart(2, p2);
            dal.Insert<UsedPart>(up1);
            dal.Commit();   

        }

        // Copiar a partir de aquí
        private void PrintSampleDB(IDAL dal)
        {
            Console.WriteLine("\n\nMOSTRANDO LOS DATOS DE LA BD");
            Console.WriteLine("============================\n");

            Console.WriteLine("\nPersonas creadas:");
            foreach (Employee p in dal.GetAll<Employee>())
                Console.WriteLine("   FullName: " + p.FullName + " Id: " + p.Id + " Password: " + p.Password);

            // Show the rest of the database
            Console.WriteLine("\nPiezas creadas:");
            foreach (Part p in dal.GetAll<Part>())
                Console.WriteLine("   Code: " + p.Code + " Description: " + p.Description + " CurrentQuantity: " + p.CurrentQuantity);

            Console.WriteLine("\nÁreas, Indicencias, Órdenes de trabajo y piezas pedidas creadas:");
            foreach (Area a in dal.GetAll<Area>())
            {
                Console.WriteLine("   Name: " + a.Name);
                foreach (Incident i in a.Incidents)
                {
                    Console.WriteLine("      Incident Id: " + i.Id + " ReportDate: " + i.ReportDate + " Description: " + i.Description);
                    WorkOrder o = i.WorkOrder;
                    if (o != null)
                    {
                        Console.WriteLine("          WorkOrder Id: " + o.Id + " StartDate: " + o.StartDate);
                        foreach (UsedPart up in o.UsedParts)
                        {
                            Console.WriteLine("             Part Description: " + up.Part.Description + " Quantity: " + up.Quantity);
                        }
                    }

                }
            }


        }

    }

}
