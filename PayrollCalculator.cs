namespace MzansiPayrollSystem
{
    public class PayrollCalculator
    {
        public const decimal HourlyRate = 950m;

        public decimal CalculateGrossPay(decimal hoursWorked)
        {
            return hoursWorked * HourlyRate;
        }

        public decimal CalculateUIF(decimal grossPay)
        {
            return grossPay * 0.01m;
        }

        public decimal CalculatePAYE(decimal grossPay, int dependents)
        {
            return (grossPay - (grossPay * 0.0575m * dependents)) * 0.25m;
        }

        public decimal CalculateMembershipFee(decimal grossPay)
        {
            return grossPay * 0.13m;
        }

        public decimal CalculateTotalDeductions(decimal uif, decimal paye, decimal membershipFee)
        {
            return uif + paye + membershipFee;
        }

        public decimal CalculateNetPay(decimal grossPay, decimal totalDeductions)
        {
            return grossPay - totalDeductions;
        }
    }
}