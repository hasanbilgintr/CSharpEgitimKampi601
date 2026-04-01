using MongoDB.Driver;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi601
{
    public partial class FrmEmployee : Form
    {
        public FrmEmployee()
        {
            InitializeComponent();
        }
        string connectionString = Constants.connection;


        void EmployeeList()
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string query = "Select * From Employees";
            var command = new NpgsqlCommand(query, connection);
            var adapter = new NpgsqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
            connection.Close();
        }


        void DepartmentList()
        {
            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string query = "Select * From Departments ORDER BY departmentid ASC ";
            var command = new NpgsqlCommand(query, connection);
            var adapter = new NpgsqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            cmbDepartment.DisplayMember = "DepartmentName";
            cmbDepartment.ValueMember = "DepartmentId";
            cmbDepartment.DataSource = dataTable;
            connection.Close();
        }

        private void FrmEmployee_Load(object sender, EventArgs e)
        {
            DepartmentList();
            EmployeeList();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            EmployeeList();

        }

        private void bntAdd_Click(object sender, EventArgs e)
        {
            string employeeName = txtEmployeeName.Text;
            string employeeSurname = txtEmployeeSurname.Text;
            decimal employeeSalaray = decimal.Parse(txtEmployeeSalary.Text);
            int departmentId = int.Parse(cmbDepartment.SelectedValue.ToString());

            var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            string query = "insert into Employees (EmployeeName, EmployeeSurname, EmployeeSalary, Departmentid) values (@employeeName, @employeeSurname, @employeeSalary, @departmentid)";
            var command = new NpgsqlCommand(query, connection);
            command.Parameters.AddWithValue("@employeeName", employeeName);
            command.Parameters.AddWithValue("@employeeSurname", employeeSurname);
            command.Parameters.AddWithValue("@employeeSalary", employeeSalaray);
            command.Parameters.AddWithValue("@departmentid", departmentId);
            command.ExecuteNonQuery();
            MessageBox.Show("Ekleme işlemi başarılı");
            connection.Close();
            EmployeeList();
        }
    }
}
/*
 Create Table Departments
(
DepartmentId serial primary key,
DepartmanName varchar(100) not null

)

Create Table Employees
(
EmployeeId serial primary key,
EmployeeName varchar (50) not null,
EmployeeSurname varchar (50) not null,
EmployeeSalary decimal not null,
DepartmentId int,
-- on delete cascade ilişkili olan tablo kaydı silindiğinde bu kayıtta silinsin demek.
Foreign Key (DepartmentId) references Departments(DepartmentId) on delete cascade
)
 
 
 
 */