using System.Collections.Generic;
using System.Linq;
using ManteHos.Persistence;

namespace ManteHos.Entities
{
    public partial class Operator
    {
        public Operator():base()
        {
            WorkOrders = new List<WorkOrder>();
        }

        public Operator(string FullName,
                        string Id,
                        string Password,
                        Shift shift)
            :base(FullName, Id, Password)
        {
            Shift = shift;
            WorkOrders = new List<WorkOrder>();
        }

        public ICollection<WorkOrder> GetOpenWorkOrders()
        {
            return this.WorkOrders.Where(wo => wo.EndDate == null).ToList();
        }
    }
}
