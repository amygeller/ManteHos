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
    }
}
