using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace gwen_salon_actual
{
    public class Service
    {
        public int ServiceId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Service(int id, string name, string description)
        {
            this.ServiceId = id;
            this.Name = name;
            this.Description = description;
        }
        public Service(string name, string description)
        {
            this.Name = name;
            this.Description = description;
        }
        public override string ToString() => Name;
    }
}
