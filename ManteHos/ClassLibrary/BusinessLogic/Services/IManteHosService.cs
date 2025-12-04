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

        void ReportIncident(string department, string description, Employee reporter);

        //returns incidents that are created and waiting for a Head to review them, current user must be a Head
        IEnumerable<Incident> GetIncidentsPendingReview();

        //accepts incident by assigning area and priority and then marks it as accepted
        //id of incident to accept, name of area to assign, priority to assign
        void AcceptIncident(int incidentId, string areaName, Priority priority);

        //rejects an incident with reason
        //id of incident to reject, reason for rejection
        void RejectIncident(int incidentId, string rejectionReason);
        Employee GetLoggedEmployee();

        ICollection<WorkOrder> GetOperatorOpenWorkOrders();
        WorkOrder GetWorkOrder(int woID);

    }
}
