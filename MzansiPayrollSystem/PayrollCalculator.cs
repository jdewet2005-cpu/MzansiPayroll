using System;

namespace MzansiPayrollSystem
{
    public class PayrollCalculator
    {
        // Business Rule: R950.00 per hour
        public const double HourlyRate = 950.00;

        public double CalculateGrossPay(double hoursWorked)
        {
            return hoursWorked * HourlyRate;
        }

        public double CalculateUIF(double grossPay)
        {
            // Business Rule: 1% of gross pay
            return grossPay * 0.01;
        }

        public double CalculateMembershipFee(double grossPay)
        {
            // Business Rule: 13% of gross pay
            return grossPay * 0.13;
        }

        public double CalculatePAYE(double grossPay, int dependents)
        {
            // Business Rule: (Gross Pay - (Gross Pay * 0.0575 * Number of Dependents)) * 25%
            return (grossPay - (grossPay * 0.0575 * dependents)) * 0.25;
        }

        public double CalculateNetPay(double grossPay, double uif, double paye, double membership)
        {
            // Business Rule: Gross Pay – UIF – PAYE – Membership Fee
            return grossPay - uif - paye - membership;
        }
    }
}