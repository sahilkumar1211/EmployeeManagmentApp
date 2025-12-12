using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagmentApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private NpgsqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
            return new NpgsqlConnection(connStr);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // -------------------- ADD --------------------
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (var con = GetConnection())
            {
                con.Open();
                string query = "INSERT INTO employee (name, department, designation, salary) VALUES (@name, @dept, @desig, @sal)";
                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", textBoxName.Text);
                    cmd.Parameters.AddWithValue("@dept", textBoxDepartment.Text);
                    cmd.Parameters.AddWithValue("@desig", textBoxDesignation.Text);
                    cmd.Parameters.AddWithValue("@sal", float.Parse(textBoxSalary.Text));

                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Employee Added Successfully!");
            }
        }

        // -------------------- LOAD --------------------
        private void buttonLoad_Click(object sender, EventArgs e)
        {
            using (var con = GetConnection())
            {
                con.Open();
                string query = "SELECT * FROM employee";
                using (var cmd = new NpgsqlCommand(query, con))
                {
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridViewEmployees.DataSource = dt;
                }
            }
        }

        // -------------------- ROW CLICK (Correct Event) --------------------
        private void dataGridViewEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewEmployees.Rows[e.RowIndex];

                textBoxID.Text = row.Cells["employee_id"].Value.ToString();
                textBoxName.Text = row.Cells["name"].Value.ToString();
                textBoxDepartment.Text = row.Cells["department"].Value.ToString();
                textBoxDesignation.Text = row.Cells["designation"].Value.ToString();
                textBoxSalary.Text = row.Cells["salary"].Value.ToString();
            }
        }

        // -------------------- UPDATE (Fix: now uses employee_id) --------------------
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            using (var con = GetConnection())
            {
                con.Open();

                // FIXED QUERY
                string query = "UPDATE employee SET name=@name, department=@dept, designation=@desig, salary=@sal WHERE employee_id=@id";

                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", int.Parse(textBoxID.Text));   // FIXED
                    cmd.Parameters.AddWithValue("@name", textBoxName.Text);
                    cmd.Parameters.AddWithValue("@dept", textBoxDepartment.Text);
                    cmd.Parameters.AddWithValue("@desig", textBoxDesignation.Text);
                    cmd.Parameters.AddWithValue("@sal", float.Parse(textBoxSalary.Text));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Employee Updated Successfully!");
            }
        }

        // -------------------- DELETE --------------------
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            using (var con = GetConnection())
            {
                con.Open();
                string query = "DELETE FROM employee WHERE employee_id=@id";

                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", int.Parse(textBoxID.Text));
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Employee Deleted Successfully!");
            }
        }

        private void textBoxID_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        // KEEP THIS EMPTY (Do NOT remove)
        private void dataGridViewEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}

