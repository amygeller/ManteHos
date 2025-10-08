using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Area
    {
        public Area() { }

        public Area(int id, string name)
        {
            //this.ID = id; need to let EF assign value
            this.Name = name;
        }
    }
}
