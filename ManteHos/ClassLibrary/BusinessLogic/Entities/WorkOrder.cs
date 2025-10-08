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
        public WorkOrder(DateTime startDate, String repairReport, DateTime? endDate = null):this ()
        {
            this.StartDate = startDate;
            this.RepairReport = repairReport;
            this.EndDate = endDate;
        }
    }
}
