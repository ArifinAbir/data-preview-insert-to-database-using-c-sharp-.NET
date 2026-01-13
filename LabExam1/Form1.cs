using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LabExam1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtCustomerName.Text;
                string country = cmbCountry.SelectedItem?.ToString() ?? "";
                
                string gender = "";
                if (rbMale.Checked) gender = "Male";
                else if (rbFemale.Checked) gender = "Female";

                List<string> hobbies = new List<string>();
                if (chkReading.Checked) hobbies.Add("Reading");
                if (chkPainting.Checked) hobbies.Add("Painting");
                string hobbyStr = string.Join(", ", hobbies);

                string status = "";
                if (rbMarried.Checked) status = "Married";
                else if (rbUnmarried.Checked) status = "Unmarried";

                Form2 form2 = new Form2();
                form2.SetCustomerData(name, country, gender, hobbyStr, status);
                form2.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening preview: " + ex.Message);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtCustomerName.Text;
                string country = cmbCountry.SelectedItem?.ToString() ?? "";

                string gender = "";
                if (rbMale.Checked) gender = "Male";
                else if (rbFemale.Checked) gender = "Female";

                List<string> hobbies = new List<string>();
                if (chkReading.Checked) hobbies.Add("Reading");
                if (chkPainting.Checked) hobbies.Add("Painting");
                string hobbyStr = string.Join(", ", hobbies);

                string status = "";
                if (rbMarried.Checked) status = "Married";
                else if (rbUnmarried.Checked) status = "Unmarried";

                
                string connectionString = "server=localhost;user=root;database=Customer;port=3306;password=;";

                string query = "INSERT INTO customers (customer_name, country, gender, hobbies, status) VALUES (@customer_name, @country, @gender, @hobbies, @status)";

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@customer_name", name);
                        cmd.Parameters.AddWithValue("@country", country);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@hobbies", hobbyStr);
                        cmd.Parameters.AddWithValue("@status", status);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Data submitted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting data: " + ex.Message);
            }
        }
    }
}
