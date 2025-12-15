using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManteHos.Services;

namespace ManteHos.Entities
{
    public partial class WorkOrder
    {
        public WorkOrder()
        {
            UsedParts = new List<UsedPart>();
            Operators = new List<Operator>();
        }

        //:this() calls on constructor with no parameters
        public WorkOrder(DateTime startDate, Incident incidence):this ()
        {
            this.StartDate = startDate;
            this.Incident = incidence; 
        }

        public UsedPart AddUsedPart(int aQuantity, Part aPart)
        {
            UsedPart uP = new UsedPart(aQuantity, aPart);
            UsedParts.Add(uP);
            return uP;
        }

        public void AddOperator(Operator op1)
        {
            if (!Operators.Contains(op1))
                Operators.Add(op1);
        }

        public void RemoveOperator(Operator op1)
        {
            if (Operators.Contains(op1))
                Operators.Remove(op1);
        }

        public void Close(DateTime endDate, string RepairReport)
        {
            if(endDate > DateTime.Now){
                throw new ServiceException("The end date can not be in the future");
            } else { this.EndDate = endDate; }

            if (RepairReport == null){  throw new ServiceException("Please enter a repair report"); }
            else {  this.RepairReport = RepairReport; }

            //loop through used parts to see if any needed = false
            if (UsedParts.Any(upart => upart.Needed)) //Any returns true if NOT empty
            {
                throw new ServiceException("Used Parts still needed");
            }
            else
            {
                //Update incident
                Incident.Status = Status.Completed;
            }

        }
    }
}
