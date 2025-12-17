using gwen_salon_actual.Repos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gwen_salon_actual
{
    public partial class GwenForm : Form
    {
        private Panel panel1;
        private Label label1;
        private ComboBox cmbCustomer;
        private Label label2;
        private Button btnViewTransactions;
        private Button btnBuy;
        private NumericUpDown nudAmount;
        private Label label3;
        private ComboBox cmbService;
        private DataGridView dgvTransactions;
        private Label label4;
        private ComboBox cmbAdminView;
        private DataGridView dgvAdmin;
        private Button btnAdminUpdate;
        private Button btnAdminDelete;
        private Button btnAdminCreate;
        private SplitContainer splitContainer1;

        // Sherwin Data
        string connection = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        private List<Customer> customers;
        private List<Service> services;
        private List<Transaction> transactions = new List<Transaction>();
        
        private Customer currentCustomer;
        private Service currentService;


        // Repos
        CustomerRepository customerRepository;
        ServiceRepository serviceRepository;
        TransactionRepository transactionRepository;



        public GwenForm()
        {
            InitializeComponent();
            Setup();
        }
        private async void GwenForm_Load(object sender, EventArgs e)
        {
            await LoadData();
        }

        // Setup stuff
        private void Setup()
        {
            cmbAdminView.Items.AddRange(new string[] { "Services", "Customer" });
        }

        private async Task LoadData()
        {
            Debug.WriteLine("Loading data...");

            // Customer
            customerRepository = new CustomerRepository(connection);
            customers = await customerRepository.ReadAll();
            //string[] customerNames = customers
            //    .Select(c => c.FirstName).ToArray();


            // Service
            serviceRepository = new ServiceRepository(connection);
            services = await serviceRepository.ReadAll();
            //string[] serviceNames = services
            //    .Select(s => s.Name).ToArray();

            // Transaction
            transactionRepository = new TransactionRepository(connection);
            transactions = await transactionRepository.ReadAll();


            // ComboBoxes idk
            cmbCustomer.Items.Clear();
            cmbCustomer.Items.AddRange(customers.ToArray());
            cmbService.Items.Clear();
            cmbService.Items.AddRange(services.ToArray());

            Debug.WriteLine("Done Loading data !");
            Debug.WriteLine("Update data source");
        }
        private async Task RefreshData()
        {
            await LoadData();
            LoadAdminData();
        }

        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.btnViewTransactions = new System.Windows.Forms.Button();
            this.btnBuy = new System.Windows.Forms.Button();
            this.nudAmount = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAdminUpdate = new System.Windows.Forms.Button();
            this.btnAdminDelete = new System.Windows.Forms.Button();
            this.btnAdminCreate = new System.Windows.Forms.Button();
            this.dgvAdmin = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbAdminView = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmin)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btnAdminUpdate);
            this.splitContainer1.Panel2.Controls.Add(this.btnAdminDelete);
            this.splitContainer1.Panel2.Controls.Add(this.btnAdminCreate);
            this.splitContainer1.Panel2.Controls.Add(this.dgvAdmin);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.cmbAdminView);
            this.splitContainer1.Size = new System.Drawing.Size(1114, 584);
            this.splitContainer1.SplitterDistance = 371;
            this.splitContainer1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvTransactions);
            this.panel1.Controls.Add(this.btnViewTransactions);
            this.panel1.Controls.Add(this.btnBuy);
            this.panel1.Controls.Add(this.nudAmount);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cmbService);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cmbCustomer);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(371, 584);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // dgvTransactions
            // 
            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransactions.Location = new System.Drawing.Point(12, 168);
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.Size = new System.Drawing.Size(331, 244);
            this.dgvTransactions.TabIndex = 9;
            this.dgvTransactions.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnViewTransactions
            // 
            this.btnViewTransactions.Location = new System.Drawing.Point(112, 139);
            this.btnViewTransactions.Name = "btnViewTransactions";
            this.btnViewTransactions.Size = new System.Drawing.Size(120, 23);
            this.btnViewTransactions.TabIndex = 8;
            this.btnViewTransactions.Text = "View Transactions";
            this.btnViewTransactions.UseVisualStyleBackColor = true;
            this.btnViewTransactions.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnBuy
            // 
            this.btnBuy.Location = new System.Drawing.Point(15, 139);
            this.btnBuy.Name = "btnBuy";
            this.btnBuy.Size = new System.Drawing.Size(91, 23);
            this.btnBuy.TabIndex = 7;
            this.btnBuy.Text = "Buy";
            this.btnBuy.UseVisualStyleBackColor = true;
            this.btnBuy.Click += new System.EventHandler(this.button2_Click);
            // 
            // nudAmount
            // 
            this.nudAmount.Location = new System.Drawing.Point(112, 69);
            this.nudAmount.Name = "nudAmount";
            this.nudAmount.Size = new System.Drawing.Size(120, 20);
            this.nudAmount.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Amount";
            // 
            // cmbService
            // 
            this.cmbService.FormattingEnabled = true;
            this.cmbService.Location = new System.Drawing.Point(112, 33);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(121, 21);
            this.cmbService.TabIndex = 4;
            this.cmbService.SelectedIndexChanged += new System.EventHandler(this.cmbServices_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Select Service";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(112, 6);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(121, 21);
            this.cmbCustomer.TabIndex = 1;
            this.cmbCustomer.SelectedIndexChanged += new System.EventHandler(this.cmbCustomer_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select User";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnAdminUpdate
            // 
            this.btnAdminUpdate.Location = new System.Drawing.Point(216, 429);
            this.btnAdminUpdate.Name = "btnAdminUpdate";
            this.btnAdminUpdate.Size = new System.Drawing.Size(92, 38);
            this.btnAdminUpdate.TabIndex = 5;
            this.btnAdminUpdate.Text = "Update";
            this.btnAdminUpdate.UseVisualStyleBackColor = true;
            this.btnAdminUpdate.Click += new System.EventHandler(this.btnAdminUpdate_Click);
            // 
            // btnAdminDelete
            // 
            this.btnAdminDelete.Location = new System.Drawing.Point(118, 429);
            this.btnAdminDelete.Name = "btnAdminDelete";
            this.btnAdminDelete.Size = new System.Drawing.Size(92, 38);
            this.btnAdminDelete.TabIndex = 4;
            this.btnAdminDelete.Text = "Delete";
            this.btnAdminDelete.UseVisualStyleBackColor = true;
            this.btnAdminDelete.Click += new System.EventHandler(this.btnAdminDelete_Click);
            // 
            // btnAdminCreate
            // 
            this.btnAdminCreate.Location = new System.Drawing.Point(20, 429);
            this.btnAdminCreate.Name = "btnAdminCreate";
            this.btnAdminCreate.Size = new System.Drawing.Size(92, 38);
            this.btnAdminCreate.TabIndex = 3;
            this.btnAdminCreate.Text = "Create";
            this.btnAdminCreate.UseVisualStyleBackColor = true;
            this.btnAdminCreate.Click += new System.EventHandler(this.btnAdminCreate_Click);
            // 
            // dgvAdmin
            // 
            this.dgvAdmin.AllowUserToAddRows = false;
            this.dgvAdmin.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdmin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdmin.Location = new System.Drawing.Point(20, 44);
            this.dgvAdmin.Name = "dgvAdmin";
            this.dgvAdmin.ReadOnly = true;
            this.dgvAdmin.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdmin.Size = new System.Drawing.Size(568, 368);
            this.dgvAdmin.TabIndex = 2;
            this.dgvAdmin.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Select View";
            // 
            // cmbAdminView
            // 
            this.cmbAdminView.FormattingEnabled = true;
            this.cmbAdminView.Location = new System.Drawing.Point(86, 6);
            this.cmbAdminView.Name = "cmbAdminView";
            this.cmbAdminView.Size = new System.Drawing.Size(121, 21);
            this.cmbAdminView.TabIndex = 0;
            this.cmbAdminView.SelectedIndexChanged += new System.EventHandler(this.cmbAdminView_SelectedIndexChanged);
            // 
            // GwenForm
            // 
            this.ClientSize = new System.Drawing.Size(1114, 584);
            this.Controls.Add(this.splitContainer1);
            this.Name = "GwenForm";
            this.Load += new System.EventHandler(this.GwenForm_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmin)).EndInit();
            this.ResumeLayout(false);

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Create Transaction and call transaction repository
            MessageBox.Show($"{currentCustomer.FirstName} bought {(int)nudAmount.Value} of {((Service)cmbService.SelectedItem).Name}");
            Transaction transaction = new Transaction(
                    currentCustomer.CustomerId,
                    currentService.ServiceId,
                    (int)nudAmount.Value,
                    DateTime.Now
                );

            transactionRepository.Create(transaction);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dgvTransactions.DataSource = null;
            dgvTransactions.DataSource = transactions;
        }

        private void cmbAdminView_SelectedIndexChanged(object sender, EventArgs e)
            => LoadAdminData();

        private void LoadAdminData()
        {
            Debug.WriteLine("Datasource changed");

            string view = cmbAdminView.SelectedItem.ToString();
            if (view == "Services")
            {
                dgvAdmin.DataSource = null;
                dgvAdmin.DataSource = services;
            }
            else if (view == "Customer")
            {
                dgvAdmin.DataSource = null;
                dgvAdmin.DataSource = customers;
            }
        }

        private async void btnAdminCreate_Click(object sender, EventArgs e)
        {
            if (dgvAdmin.DataSource == null)
            {
                MessageBox.Show("Select a table first.");
                return;
            }
            string view = cmbAdminView.SelectedItem.ToString();

            switch (view)
            {
                case "Services":
                    string name = Prompt.ShowDialog("Enter name:", "Create Service");
                    string description = Prompt.ShowDialog("Enter description:", "Create Service");

                    if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(description))
                    {
                        Service service = new Service(name, description);
                        serviceRepository.Create(service);
                        await RefreshData();
                    }
                    break;
                case "Customer":
                    string firstName = Prompt.ShowDialog("Enter first name:", "Create Customer");
                    string lastName = Prompt.ShowDialog("Enter last name:", "Create Customer");
                    string customerType = Prompt.ShowDialog("Enter type:", "Create Customer");

                    if (!string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName) && !string.IsNullOrWhiteSpace(customerType)) 
                    {
                        Customer customer = new Customer(firstName, lastName, customerType);
                        customerRepository.Create(customer);
                        await RefreshData();
                    }
                    break;
                default:
                    break;
            }
        }

        private async void btnAdminDelete_Click(object sender, EventArgs e)
        {
            if (dgvAdmin.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row to delete.");
                return;
            }

            string view = cmbAdminView.SelectedItem.ToString();
            switch (view)
            {
                case "Services":
                    var service = (Service)dgvAdmin.SelectedRows[0].DataBoundItem;
                    serviceRepository.Delete(service.ServiceId);
                    await RefreshData();
                    break;

                case "Customer":
                    var customer = (Customer)dgvAdmin.SelectedRows[0].DataBoundItem;
                    customerRepository.Delete(customer.CustomerId);
                    await RefreshData();
                    break;

                default:
                    break;
            }
        }
        private async void btnAdminUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAdmin.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a row to update.");
                return;
            }
            string view = cmbAdminView.SelectedItem.ToString();
            switch (view)
            {
                case "Services":
                    var service = (Service)dgvAdmin.SelectedRows[0].DataBoundItem;
                    int serviceId = service.ServiceId;

                    string name = Prompt.ShowDialog("Enter name:", "Create Service");
                    string description = Prompt.ShowDialog("Enter description:", "Create Service");

                    if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(description))
                    {
                        serviceRepository.Update(new Service(serviceId, name, description));
                        await RefreshData();
                    }
                    break;
                case "Customer":
                    var customer = (Customer)dgvAdmin.SelectedRows[0].DataBoundItem;
                    int customerId = customer.CustomerId;

                    string firstName = Prompt.ShowDialog("Enter first name:", "Create Customer");
                    string lastName = Prompt.ShowDialog("Enter last name:", "Create Customer");
                    string customerType = Prompt.ShowDialog("Enter type:", "Create Customer");

                    if (!string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName) && !string.IsNullOrWhiteSpace(customerType))
                    {
                        customerRepository.Update(new Customer(customerId, firstName, lastName, customerType));
                        await RefreshData();
                    }
                    break;
                default:
                    break;
            }
        }
        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentCustomer = (Customer)cmbCustomer.SelectedItem;
            MessageBox.Show($"Switched to customer: {currentCustomer}");
        }

        private void cmbServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentService = (Service)cmbService.SelectedItem;
            MessageBox.Show($"Switched to service: {currentService}");
        }
    }
}
