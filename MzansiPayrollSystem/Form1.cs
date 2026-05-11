using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MzansiPayrollSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // 1. Validate empty contractor name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Contractor name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Stops the code from calculating if there is an error
            }

            // 2. Validate numeric input and prevent negative values for hours worked
            if (!double.TryParse(txtHours.Text, out double hoursWorked) || hoursWorked < 0)
            {
                MessageBox.Show("Please enter a valid positive number for hours worked.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Validate numeric input, prevent negative values, and enforce limit for dependents (0-10)
            if (!int.TryParse(txtDependents.Text, out int dependents) || dependents < 0 || dependents > 10)
            {
                MessageBox.Show("Dependents must be a whole number between 0 and 10.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Instantiate your calculator class
            PayrollCalculator calc = new PayrollCalculator();

            // Perform Calculations using the class
            double grossPay = calc.CalculateGrossPay(hoursWorked);
            double uif = calc.CalculateUIF(grossPay);
            double membership = calc.CalculateMembershipFee(grossPay);
            double paye = calc.CalculatePAYE(grossPay, dependents);

            // Calculate total deductions
            double totalDeductions = uif + paye + membership;

            // Calculate final net pay
            double netPay = calc.CalculateNetPay(grossPay, uif, paye, membership);

            // Display Output (The "C" formats the numbers nicely as South African Rands)
            txtGrossPay.Text = grossPay.ToString("C");
            txtUIF.Text = uif.ToString("C");
            txtMembership.Text = membership.ToString("C");
            txtPAYE.Text = paye.ToString("C");
            txtTotalDeductions.Text = totalDeductions.ToString("C");
            txtNetPay.Text = netPay.ToString("C");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Clear inputs
            txtName.Clear();
            txtHours.Clear();
            txtDependents.Clear();

            // Clear outputs
            txtGrossPay.Clear();
            txtUIF.Clear();
            txtMembership.Clear();
            txtPAYE.Clear();
            txtTotalDeductions.Clear();
            txtNetPay.Clear();

            // Put the blinking cursor back in the name box ready for the next person
            txtName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Closes the application
            Application.Exit();
        }
    }
}