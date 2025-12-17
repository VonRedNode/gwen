using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gwen_salon_actual
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string connection = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            /* Testing stuff 
             * 
             * 
            CustomerRepository customerRepository = new CustomerRepository(connection);
            customerRepository.Update(new Customer(6, "I love gwen", "Updated", "Test"));
            customerRepository.Create(new Customer("NewLine", "TestLast",  "Repeat"));
            customerRepository.Delete(6);
            Task<List<Customer>> resList = customerRepository.ReadAll();
            Task<Customer> res = customerRepository.ReadById(15);

            Debug.WriteLine(res.Result);
            Debug.WriteLine(res.Result.FirstName);

            Debug.WriteLine(resList.Result);
            Debug.WriteLine(resList.Result.Count);
            */


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GwenForm());

            //Application.Run(new MainForm());
        }
    }
}
