using Microsoft.Data.SqlClient;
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
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string gender = comboBoxGender.SelectedItem.ToString();
            string msg;
            switch (gender)
            {
                case "Male":
                    msg = "You are Male";
                    break;
                case "Female":
                    msg = "You are Female";
                    break;
                default:
                    msg = "n\a";
                    break;
            }

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LoginPage_Click_Click(object sender, EventArgs e)
        {
            Form1 F1 = new Form1();
            F1.Show();
            this.Hide();
        }

        private void Registration_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=LAPTOP-4FL1TF0A\\sqlexpress01;Initial Catalog=army;Integrated Security=True;Trust Server Certificate=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into registration values(@username,@firstname,@lastname,@password,@address,@phoneno,@gender,@bod,@email)", conn);
            cmd.Parameters.AddWithValue("@username", textBoxUserName.Text);
            cmd.Parameters.AddWithValue("@firstname", textBoxFirstName.Text);
            cmd.Parameters.AddWithValue("@lastname", textBoxLastName.Text);
            cmd.Parameters.AddWithValue("@password", textBoxPassword.Text);
            cmd.Parameters.AddWithValue("@address", ad.Text);
            cmd.Parameters.AddWithValue("@phoneno", long.Parse(textBoxPhone.Text));
            cmd.Parameters.AddWithValue("@gender", comboBoxGender.Text);
            cmd.Parameters.AddWithValue("@bod", dateTimePickerDOB.Text);
            cmd.Parameters.AddWithValue("@email", textBoxEmail.Text);
            cmd.ExecuteNonQueryAsync();
            conn.Close();
            Regex regex_v = new Regex(@"[^@\s]+@[^@\s]+\.[^@\s]+$");
            bool isvalid_v = regex_v.IsMatch(textBoxEmail.Text);
            if (isvalid_v)
            {
                MessageBox.Show("Registration Successfully");
            }else
            {
                MessageBox.Show("Registration Invalid. Try Again.");
            }

                

        }

        private void Delete_Click_Click(object sender, EventArgs e)
        {
            textBoxUserName.Clear();
            textBoxFirstName.Clear();
            textBoxLastName.Clear();
            textBoxPassword.Clear();
            ad.Clear();
            textBoxPhone.Clear();
            textBoxEmail.Clear();

        }
    }
}
