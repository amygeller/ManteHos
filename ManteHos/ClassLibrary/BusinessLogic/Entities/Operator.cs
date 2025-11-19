using System.Collections.Generic;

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
    }
}
//do we need to define enum Shift here? or in its own file?
//cant find it anywhere using cmd+f+"enum shift"