using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace gwen_salon_actual
{
    public class Customer
    {
        public int CustomerId {  get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }  
        public string CustomerType { get; set; }
        public Customer(int id, string firstName, string lastName, string customerType) 
        { 
            this.CustomerId = id;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.CustomerType = customerType;
        }
        public Customer(string firstName, string lastName, string customerType)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.CustomerType = customerType;
        }
        public override string ToString() => FirstName;
    }
}
