using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManteHos.Entities
{
    public partial class Employee
    {
        public Employee()
        {
            ReportedIncidents = new List<Incident>();
        }

        public Employee(string FullName, string Id, string Password) :this(){
            this.FullName = FullName;
            this.Id = Id;
            this.Password = Password;
            
        }
    }
}
