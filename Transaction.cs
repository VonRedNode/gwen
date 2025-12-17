using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gwen_salon_actual
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int CustomerId { get; set; }
        public int ServiceId { get; set; }
        public int Amount { get; set; }
        public DateTime Occurred {  get; set; }
        public Transaction(int transactionId, int customerId, int serviceId, int amount, DateTime occurred)
        {
            this.TransactionId = transactionId;
            this.CustomerId = customerId;
            this.ServiceId = serviceId;
            this.Occurred = occurred;
            this.Amount = amount;
        }
        public Transaction(int customerId, int serviceId, int amount, DateTime occurred)
        {
            this.CustomerId = customerId;
            this.ServiceId = serviceId;
            this.Occurred = occurred;
            this.Amount = amount;
        }
    }
}
