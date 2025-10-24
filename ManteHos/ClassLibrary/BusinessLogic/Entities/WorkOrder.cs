using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
