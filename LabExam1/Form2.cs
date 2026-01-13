using System;
using System.Windows.Forms;

namespace LabExam1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public void SetCustomerData(string name, string country, string gender, string hobbies, string status)
        {
            lblCustomerName.Text = name;
            lblCountry.Text = country;
            lblGender.Text = gender;
            lblHobbies.Text = hobbies;
            lblStatus.Text = status;
        }
    }
}
