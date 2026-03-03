using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Payroll
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Size = new Size(1100, 900);
            this.AutoScroll = true;
        }

        private void ClearAllTextboxes(Control container)
        {
            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is TextBox)
                {
                    ctrl.Text = string.Empty;
                }
                if (ctrl.Controls.Count > 0)
                {
                    ClearAllTextboxes(ctrl);
                }
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double.TryParse(txtBIrateperhour.Text, out double BIRateperHr);
            double.TryParse(txtBIhourspercutoff.Text, out double BIHrperCutOff);
            double.TryParse(txtHIrateperhour.Text, out double HIRateperHr);
            double.TryParse(txtHIhourspercutoff.Text, out double HIHrperCutOff);
            double.TryParse(txtOIrateperhour.Text, out double OIRateperHr);
            double.TryParse(txtOIhourspercutoff.Text, out double OIHrperCutOff);

            double BIIncomeperCutoff = BIRateperHr * BIHrperCutOff;
            double HIIncomeperCutoff = HIRateperHr * HIHrperCutOff;
            double OIIncomeperCutoff = OIRateperHr * OIHrperCutOff;
            double GrossIncome = BIIncomeperCutoff + HIIncomeperCutoff + OIIncomeperCutoff;

            txtBIincomepercutoff.Text = BIIncomeperCutoff.ToString("N2");
            txtHIincomepercutoff.Text = HIIncomeperCutoff.ToString("N2");
            txtOIincomepercutoff.Text = OIIncomeperCutoff.ToString("N2");
            txtSIgrossincome.Text = GrossIncome.ToString("N2");

            double.TryParse(txtRDssscontribution.Text, out double SSSC);
            double.TryParse(txtRDphilhealthcontribution.Text, out double PhilHC);
            double.TryParse(txtRDpagibigcontribution.Text, out double PagibigC);
            double.TryParse(txtRDincometaxcontribution.Text, out double ITC);
            double.TryParse(txtODsssloan.Text, out double SSSL);
            double.TryParse(txtODpagibigloan.Text, out double PagibigL);
            double.TryParse(txtODfacultysavingsdeposit.Text, out double FacultyDeposit);
            double.TryParse(txtODfacultysavingsloan.Text, out double FacultyLoan);
            double.TryParse(txtODsalaryloan.Text, out double SalaryLoan);
            double.TryParse(txtODotherloans.Text, out double OtherLoan);

            double TotalDeduction = SSSC + PhilHC + PagibigC + ITC + SSSL + PagibigL + FacultyDeposit + FacultyLoan + SalaryLoan + OtherLoan;
            double NetIncome = GrossIncome - TotalDeduction;

            txtDStotaldeductions.Text = TotalDeduction.ToString("N2");
            txtSInetincome.Text = NetIncome.ToString("N2");

            MessageBox.Show("Calculations Updated!", "Payroll System");
        }

        private void btnPreviewDetails_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSInetincome.Text))
            {
                MessageBox.Show("Please click Calculate first.", "Warning");
                return;
            }

            Form2 payslip = new Form2();

            payslip.txtCompanyName.Text = "Lyceum of the Philippines University Cavite";
            payslip.txtEmployeeCode.Text = txtEmployeeNumber.Text;
            payslip.txtEmployeeName.Text = $"{txtSurname.Text}, {txtFirstName.Text} {txtMiddleName.Text}";
            payslip.txtDepartment.Text = txtDepartment.Text;
            payslip.txtCutOff.Text = txtPayDate.Text;

            payslip.txtBasicHours.Text = txtBIhourspercutoff.Text;
            payslip.txtBasicTaxable.Text = txtBIincomepercutoff.Text;
            payslip.txtOtherTaxable.Text = txtOIincomepercutoff.Text;
            payslip.txtHonorariumTaxable.Text = txtHIincomepercutoff.Text;

            payslip.txtWithholdingTax.Text = txtRDincometaxcontribution.Text;
            payslip.txtSSSContribution.Text = txtRDssscontribution.Text;
            payslip.txtHDMFContribution.Text = txtRDpagibigcontribution.Text;
            payslip.txtPhilHealthContribution.Text = txtRDphilhealthcontribution.Text;

            payslip.txtSummaryGrossEarnings.Text = txtSIgrossincome.Text;
            payslip.txtSummaryTotalDeductions.Text = txtDStotaldeductions.Text;
            payslip.txtSummaryNetPay.Text = txtSInetincome.Text;

            payslip.ShowDialog();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAllTextboxes(this);
            txtEmployeeNumber.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Clear all entries?", "Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                ClearAllTextboxes(this);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSInetincome.Text))
            {
                MessageBox.Show("No data to print.", "Error");
                return;
            }
            MessageBox.Show("Sending Payslip to Printer...", "Print Job");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}