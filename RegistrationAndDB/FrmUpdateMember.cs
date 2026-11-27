using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistrationAndDB
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private int Age;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmUpdateMember()
        {
            InitializeComponent();

            // Prevent numbers from being typed into the name fields
            txtLastName.KeyPress += NameTextBox_KeyPress;
            txtFirstName.KeyPress += NameTextBox_KeyPress;
            txtMiddleName.KeyPress += NameTextBox_KeyPress;

            // Allow ONLY numbers in Student ID and Age
            cbStudentID.KeyPress += NumberTextBox_KeyPress;
            txtAge.KeyPress += NumberTextBox_KeyPress;
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();
            clubRegistrationQuery.DisplayID(cbStudentID);
        }

        // Blocks digit keystrokes in Last Name, First Name, and Middle Name
        private void NameTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Numbers are not allowed in name fields.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Blocks non-numeric keystrokes (letters/symbols) in Student ID and Age
        private void NumberTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Only numbers are allowed in this field.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (long.TryParse(cbStudentID.Text, out StudentId))
            {
                clubRegistrationQuery.DisplayText(StudentId);

                txtLastName.Text = clubRegistrationQuery._LastName;
                txtFirstName.Text = clubRegistrationQuery._FirstName;
                txtMiddleName.Text = clubRegistrationQuery._MiddleName;
                txtAge.Text = clubRegistrationQuery._Age.ToString();
                cbGender.Text = clubRegistrationQuery._Gender;
                cbProgram.Text = clubRegistrationQuery._Program;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // 1. Check if any field is left blank
            if (string.IsNullOrWhiteSpace(cbStudentID.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtMiddleName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                string.IsNullOrWhiteSpace(cbGender.Text) ||
                string.IsNullOrWhiteSpace(cbProgram.Text))
            {
                MessageBox.Show("Please fill out all fields before confirming the update.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Check if any name field contains numbers (e.g., if pasted)
            if (txtLastName.Text.Any(char.IsDigit) ||
                txtFirstName.Text.Any(char.IsDigit) ||
                txtMiddleName.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Last name, First name, and Middle name cannot contain numbers.", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Validate numeric fields (Student ID and Age)
            if (!long.TryParse(cbStudentID.Text.Trim(), out StudentId) || StudentId <= 0)
            {
                MessageBox.Show("Student ID must contain numbers only.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbStudentID.Focus();
                return;
            }

            if (!int.TryParse(txtAge.Text.Trim(), out Age) || Age <= 0)
            {
                MessageBox.Show("Age must be a valid positive number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return;
            }

            try
            {
                FirstName = txtFirstName.Text.Trim();
                MiddleName = txtMiddleName.Text.Trim();
                LastName = txtLastName.Text.Trim();
                Gender = cbGender.Text;
                Program = cbProgram.Text;

                clubRegistrationQuery.UpdateStudent(StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);
                MessageBox.Show("Member record successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating member: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}