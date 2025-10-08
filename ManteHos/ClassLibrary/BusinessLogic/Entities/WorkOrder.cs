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
        }

        //:this() calls on constructor with no parameters
        public WorkOrder(String repairReport, DateTime startDate, DateTime? endDate = null):this ()
        {
            this.RepairReport = repairReport;
            this.StartDate = startDate;
            this.EndDate = endDate;
        }
    }
}
