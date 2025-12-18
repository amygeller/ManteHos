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
            if(endDate.Date > DateTime.Now.Date)
                throw new ServiceException("The end date can not be in the future");

            if (string.IsNullOrWhiteSpace(RepairReport)){  throw new ServiceException("Please enter a repair report"); }

            //loop through used parts to see if any needed
            if (this.UsedParts.Any(upart => upart.Needed)) //Any returns true if at least one element matches
            {
                throw new ServiceException("Used Parts still needed");
            }
            //All validations passed - Update state
            this.RepairReport = RepairReport;
            this.EndDate = endDate;
            this.Incident.Status = Status.Completed;

        }
    }
}
