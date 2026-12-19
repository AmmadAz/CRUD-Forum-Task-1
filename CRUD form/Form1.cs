using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Data.SqlClient;
using static System.Net.WebRequestMethods;
using System.IO;


namespace CRUD_form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var conn = new SqlConnection("Data Source=DESKTOP-CSQNJOV;Initial Catalog=\"CRUD FORUM\";Integrated Security=True;Encrypt = False;");
            var cmd = new SqlCommand("insert into Cust125 Values(@Id,@Name,@Age)", conn);
            cmd.Parameters.AddWithValue("@Id", int.Parse(ID1.Text));
            cmd.Parameters.AddWithValue("@Name", Name1.Text);
            cmd.Parameters.AddWithValue("@Age", double.Parse(age1.Text));
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Customer is Added Successfully");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var conn = new SqlConnection("Data Source=DESKTOP-CSQNJOV;Initial Catalog=\"CRUD FORUM\";Integrated Security=True;Encrypt=False");
            var cmd = new SqlCommand("Update Cust125 set Name=@Name, Age=@Age where Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", int.Parse(ID1.Text));
            cmd.Parameters.AddWithValue("@Name", Name1.Text);
            cmd.Parameters.AddWithValue("@Age", double.Parse(age1.Text));
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Customer is Updated Successfully");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var conn = new SqlConnection("Data Source=DESKTOP-CSQNJOV;Initial Catalog=\"CRUD FORUM\";Integrated Security=True;Encrypt=False");
            var cmd = new SqlCommand("Delete from Cust125 where Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", int.Parse(ID1.Text));
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Customer is Deleted Successfully");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var conn = new SqlConnection("Data Source=DESKTOP-CSQNJOV;Initial Catalog=\"CRUD FORUM\";Integrated Security=True;Encrypt=False");
            var cmd = new SqlCommand("Select *from Cust125 where Id=@Id", conn);
            cmd.Parameters.AddWithValue("@Id", int.Parse(ID1.Text));
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            DataTable DT = new DataTable();
            adp.Fill(DT);
            dataGridView1.DataSource = DT;

            MessageBox.Show("Customer is Searched Successfully");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
