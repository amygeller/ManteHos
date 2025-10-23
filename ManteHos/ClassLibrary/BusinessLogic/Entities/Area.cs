using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Area
    {
        public Area() 
        {
            Incidents = new List<Incident>();
        }



        //public Area(string aName, Master aMaster) 
        public Area(string Name, Master aMaster):this()
        {
            //this.ID = id; need to let EF assign value
            this.Name = Name;
            this.Master = aMaster;
        }
    }
}
