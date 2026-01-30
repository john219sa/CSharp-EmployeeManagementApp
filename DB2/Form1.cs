using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace DB2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            try {
                SqlConnection conn = new SqlConnection("Data Source = john; Initial Catalog = TestDB; Integrated Security = True; TrustServerCertificate = True");
                SqlCommand cmd = new SqlCommand();

                cmd.Connection = conn;
                cmd.CommandText= "insert into Emplyes Values ('"+txtId.Text+"','"+txtName.Text+"','"+txtAddres.Text+"',"+ numSalary.Value+")";

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Employee "+txtName.Text +" has been successfully added");


            }
            catch (Exception ex) {MessageBox.Show(ex.Message); }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection("Data Source = john; Initial Catalog = TestDB; Integrated Security = True; TrustServerCertificate = True");
                SqlCommand cmd = new SqlCommand();

                cmd.Connection = conn;
                cmd.CommandText = "Delete from Emplyes where Emp_ID = '"+txtId.Text+"' OR Emp_Name = '"+txtName.Text+"' OR Emp_Address = '"+txtAddres.Text+"' OR Emp_Salary ="+numSalary.Value+"";

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Employee " + txtName.Text + " has been successfully Deleted");


            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void update_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection("Data Source = john; Initial Catalog = TestDB; Integrated Security = True; TrustServerCertificate = True");
                SqlCommand cmd = new SqlCommand();

                cmd.Connection = conn;
                cmd.CommandText = "update Emplyes set Emp_Name = '"+txtName.Text+"' , Emp_Address = '"+txtAddres.Text+"' , Emp_Salary = "+numSalary.Value+" where Emp_ID = '"+txtId.Text+"'";

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Employee " + txtName.Text + " has been successfully updated");


            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void search_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                SqlConnection conn = new SqlConnection("Data Source = john; Initial Catalog = TestDB; Integrated Security = True; TrustServerCertificate = True");
                SqlCommand cmd = new SqlCommand();

                cmd.Connection = conn;
                cmd.CommandText = "select * from Emplyes where Emp_ID = "+txtId.Text+ "";

                conn.Open();
                dt.Load(cmd.ExecuteReader());

                txtName.Text = dt.Rows[0][1].ToString();
                txtAddres.Text = dt.Rows[0][2].ToString();
                numSalary.Value = Convert.ToDecimal(dt.Rows[0][3]);
                dataGridView1.DataSource = dt;
                conn.Close();
                MessageBox.Show("Employee " + txtName.Text + " has been successfully searched");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void viewAll_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                SqlConnection conn = new SqlConnection("Data Source = john; Initial Catalog = TestDB; Integrated Security = True; TrustServerCertificate = True");
                SqlCommand cmd = new SqlCommand();

                cmd.Connection = conn;
                cmd.CommandText = "select Emp_ID as 'id' ,Emp_Name as'name',Emp_Address as 'address' , Emp_Salary as 'salary' from Emplyes ";

                conn.Open();
                dt.Load(cmd.ExecuteReader());
                dataGridView1.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }  
}
