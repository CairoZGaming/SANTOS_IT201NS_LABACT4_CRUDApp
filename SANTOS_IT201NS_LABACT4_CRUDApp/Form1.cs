using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SANTOS_IT201NS_LABACT4_CRUDApp
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;database=studentdb;uid=root;pwd=123;";
        public Form1()
        {
            InitializeComponent();
        }
        private void LoadStudents()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM students";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvStudents.DataSource = dt;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtFirstname.Text) || String.IsNullOrEmpty(txtLastname.Text) || String.IsNullOrEmpty(txtCourse.Text)) 
            {
                MessageBox.Show("Please fill all fields", "Student Add");
                return;
            }
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO students(firstname, lastname, course) VALUES(@firstname,@lastname,@course)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@firstname", txtFirstname.Text);
                cmd.Parameters.AddWithValue("@lastname", txtLastname.Text);
                cmd.Parameters.AddWithValue("@course", txtCourse.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Student Added!");

                LoadStudents();

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["student_id"].Value);
                if (id == 0) { MessageBox.Show("Please select a student to update"); return; }
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "UPDATE students SET firstname=@firstname, lastname=@lastname, course=@course WHERE student_id=@id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@firstname", txtFirstname.Text);
                    cmd.Parameters.AddWithValue("@lastname", txtLastname.Text);
                    cmd.Parameters.AddWithValue("@course", txtCourse.Text);
                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Updated!");

                    LoadStudents();
                }
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvStudents.SelectedRows[0].Cells["student_id"].Value);
                if (id == 0) { MessageBox.Show("Please select a student to delete"); return; }
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM students WHERE student_id=@id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", id);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Deleted!");

                    LoadStudents();
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                txtFirstname.Text = row.Cells["firstname"].Value.ToString();
                txtLastname.Text = row.Cells["lastname"].Value.ToString();
                txtCourse.Text = row.Cells["course"].Value.ToString();
            }        
        }
        
    }
}
