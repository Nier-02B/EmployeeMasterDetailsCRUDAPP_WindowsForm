using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeMasterDetailsCRUDAPP.CrystalReport
{
    public partial class EmployeeCRV : Form
    {
        private MasterDetailsDBDataSet masterDetailsDBDataSet;

        public EmployeeCRV()
        {
            InitializeComponent();
            masterDetailsDBDataSet = new MasterDetailsDBDataSet();
        }

        private void EmployeeCRV_Load(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\MasterDetailsDB.mdf;Integrated Security=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter daEmp = new SqlDataAdapter("SELECT * FROM Employee", con);
                daEmp.Fill(masterDetailsDBDataSet, "Employee");

                SqlDataAdapter daPos = new SqlDataAdapter("SELECT * FROM Position", con);
                daPos.Fill(masterDetailsDBDataSet, "Position");

                SqlDataAdapter daComp = new SqlDataAdapter("SELECT * FROM EmpCompany", con);
                daComp.Fill(masterDetailsDBDataSet, "EmpCompany");
            }

            CrEmployeeReport crpt = new CrEmployeeReport();
            crpt.SetDataSource(masterDetailsDBDataSet);
            crystalReportViewer1.ReportSource = crpt;
            crystalReportViewer1.Refresh();
        }
    }
}
