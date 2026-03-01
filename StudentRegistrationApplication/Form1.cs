using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadDate();
        }

        private void LoadDate()
        {
          
            for (int day = 1; day <= 31; day++)
            {
                dayComboBox.Items.Add(day);
            }

        
            for (int month = 1; month <= 12; month++)
            {
                monthComboBox.Items.Add(month);
            }

           
            int currentYear = DateTime.Now.Year;
            for (int year = 1900; year <= currentYear; year++)
            {
                yearComboBox.Items.Add(year);
            }
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            string lastName = lastnameBox.Text;
            string firstName = firstnameBox.Text;
            string middleName = middlenameBox.Text;

            string gender = "";

            // Decision Statement for Gender
            if (maleBtn.Checked)
            {
                gender = "Male";
            }
            else if (maleBtn.Checked)
            {
                gender = "Female";
            }
            else
            {
                gender = "Not Selected";
            }

            string day = dayComboBox.Text;
            string month = monthComboBox.Text;
            string year = yearComboBox.Text;

            MessageBox.Show(
            "Student Information\n\n" +
            "Last Name: " + lastName + "\n" +
            "First Name: " + firstName + "\n" +
            "Middle Name: " + middleName + "\n" +
            "Gender: " + gender + "\n" +
            "Date of Birth: " + month + "/" + day + "/" + year +
            "\n\nRegistration Completed!",
            "Registration Completed",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );
        }


    }
}
