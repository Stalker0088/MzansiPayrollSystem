using System;
using System.Drawing;
using System.Windows.Forms;

namespace MzansiPayrollSystem
{
    public partial class Form1 : Form
    {
        private Label lblTitle;
        private Label lblName;
        private Label lblHours;
        private Label lblDependents;

        private TextBox txtName;
        private TextBox txtHours;
        private TextBox txtDependents;

        private Button btnCalculate;
        private Button btnReset;
        private Button btnExit;

        private Label lblGrossPay;
        private Label lblUIF;
        private Label lblPAYE;
        private Label lblMembership;
        private Label lblTotalDeductions;
        private Label lblNetPay;

        private PayrollCalculator calculator = new PayrollCalculator();

        public Form1()
        {
            InitializeComponent();
            BuildForm();
        }

        private void BuildForm()
        {
            this.Text = "Mzansi Tech Contractors Payroll System";
            this.Size = new Size(620, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            lblTitle = new Label();
            lblTitle.Text = "Mzansi Tech Contractors Payroll System";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.Location = new Point(90, 20);
            lblTitle.Size = new Size(450, 35);
            this.Controls.Add(lblTitle);

            lblName = new Label();
            lblName.Text = "Contractor Name:";
            lblName.Location = new Point(60, 85);
            lblName.Size = new Size(150, 25);
            this.Controls.Add(lblName);

            txtName = new TextBox();
            txtName.Location = new Point(230, 85);
            txtName.Size = new Size(260, 25);
            this.Controls.Add(txtName);

            lblHours = new Label();
            lblHours.Text = "Hours Worked:";
            lblHours.Location = new Point(60, 125);
            lblHours.Size = new Size(150, 25);
            this.Controls.Add(lblHours);

            txtHours = new TextBox();
            txtHours.Location = new Point(230, 125);
            txtHours.Size = new Size(260, 25);
            this.Controls.Add(txtHours);

            lblDependents = new Label();
            lblDependents.Text = "Dependents:";
            lblDependents.Location = new Point(60, 165);
            lblDependents.Size = new Size(150, 25);
            this.Controls.Add(lblDependents);

            txtDependents = new TextBox();
            txtDependents.Location = new Point(230, 165);
            txtDependents.Size = new Size(260, 25);
            this.Controls.Add(txtDependents);

            btnCalculate = new Button();
            btnCalculate.Text = "Calculate";
            btnCalculate.Location = new Point(100, 220);
            btnCalculate.Size = new Size(120, 35);
            btnCalculate.Click += BtnCalculate_Click;
            this.Controls.Add(btnCalculate);

            btnReset = new Button();
            btnReset.Text = "Reset";
            btnReset.Location = new Point(250, 220);
            btnReset.Size = new Size(120, 35);
            btnReset.Click += BtnReset_Click;
            this.Controls.Add(btnReset);

            btnExit = new Button();
            btnExit.Text = "Exit";
            btnExit.Location = new Point(400, 220);
            btnExit.Size = new Size(120, 35);
            btnExit.Click += BtnExit_Click;
            this.Controls.Add(btnExit);

            lblGrossPay = CreateOutputLabel("Gross Pay: R0.00", 285);
            lblUIF = CreateOutputLabel("UIF Deduction: R0.00", 320);
            lblPAYE = CreateOutputLabel("PAYE Deduction: R0.00", 355);
            lblMembership = CreateOutputLabel("Membership Fee: R0.00", 390);
            lblTotalDeductions = CreateOutputLabel("Total Deductions: R0.00", 425);
            lblNetPay = CreateOutputLabel("Net Pay: R0.00", 460);
        }

        private Label CreateOutputLabel(string text, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(100, y);
            label.Size = new Size(400, 25);
            label.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(label);
            return label;
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the contractor name.");
                return;
            }

            if (!decimal.TryParse(txtHours.Text, out decimal hoursWorked))
            {
                MessageBox.Show("Please enter a valid numeric value for hours worked.");
                return;
            }

            if (!int.TryParse(txtDependents.Text, out int dependents))
            {
                MessageBox.Show("Please enter a valid numeric value for dependents.");
                return;
            }

            if (hoursWorked < 0)
            {
                MessageBox.Show("Hours worked cannot be negative.");
                return;
            }

            if (dependents < 0)
            {
                MessageBox.Show("Dependents cannot be negative.");
                return;
            }

            if (dependents > 10)
            {
                MessageBox.Show("Dependents cannot be greater than 10.");
                return;
            }

            decimal grossPay = calculator.CalculateGrossPay(hoursWorked);
            decimal uif = calculator.CalculateUIF(grossPay);
            decimal paye = calculator.CalculatePAYE(grossPay, dependents);
            decimal membership = calculator.CalculateMembershipFee(grossPay);
            decimal totalDeductions = calculator.CalculateTotalDeductions(uif, paye, membership);
            decimal netPay = calculator.CalculateNetPay(grossPay, totalDeductions);

            lblGrossPay.Text = "Gross Pay: " + grossPay.ToString("C");
            lblUIF.Text = "UIF Deduction: " + uif.ToString("C");
            lblPAYE.Text = "PAYE Deduction: " + paye.ToString("C");
            lblMembership.Text = "Membership Fee: " + membership.ToString("C");
            lblTotalDeductions.Text = "Total Deductions: " + totalDeductions.ToString("C");
            lblNetPay.Text = "Net Pay: " + netPay.ToString("C");
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtHours.Clear();
            txtDependents.Clear();

            lblGrossPay.Text = "Gross Pay: R0.00";
            lblUIF.Text = "UIF Deduction: R0.00";
            lblPAYE.Text = "PAYE Deduction: R0.00";
            lblMembership.Text = "Membership Fee: R0.00";
            lblTotalDeductions.Text = "Total Deductions: R0.00";
            lblNetPay.Text = "Net Pay: R0.00";

            txtName.Focus();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}