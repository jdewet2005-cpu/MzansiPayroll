using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiPayrollSystem;

namespace MzansiPayrollTests
{
    [TestClass]
    public class PayrollCalculatorTests
    {
        // Required for logging test outputs for your rubric
        public TestContext TestContext { get; set; }

        [TestMethod]
        [TestCategory("Unit")]
        public void CalculateGrossPay_ValidHours_ReturnsCorrectAmount()
        {
            // Arrange
            PayrollCalculator calc = new PayrollCalculator();
            double hours = 40;
            double expected = 38000; // 40 * R950

            // Act
            double actual = calc.CalculateGrossPay(hours);

            // Assert
            Assert.AreEqual(expected, actual);
            TestContext.WriteLine($"Expected Gross Pay: {expected:C}, Actual: {actual:C}");
        }

        [TestMethod]
        [TestCategory("Unit")]
        public void CalculateUIF_ValidGrossPay_ReturnsCorrectDeduction()
        {
            // Arrange
            PayrollCalculator calc = new PayrollCalculator();
            double grossPay = 38000;
            double expected = 380;   // 1% of R38,000

            // Act
            double actual = calc.CalculateUIF(grossPay);

            // Assert
            Assert.AreEqual(expected, actual);
            TestContext.WriteLine($"Expected UIF: {expected:C}, Actual: {actual:C}");
        }

        [TestMethod]
        [TestCategory("Unit")]
        public void CalculateMembershipFee_ValidGrossPay_ReturnsCorrectDeduction()
        {
            // Arrange
            PayrollCalculator calc = new PayrollCalculator();
            double grossPay = 38000;
            double expected = 4940; // 13% of R38,000

            // Act
            double actual = calc.CalculateMembershipFee(grossPay);

            // Assert
            Assert.AreEqual(expected, actual);
            TestContext.WriteLine($"Expected Membership Fee: {expected:C}, Actual: {actual:C}");
        }

        [TestMethod]
        [TestCategory("Unit")]
        public void CalculatePAYE_ValidInputs_ReturnsCorrectDeduction()
        {
            // Arrange
            PayrollCalculator calc = new PayrollCalculator();
            double grossPay = 38000;
            int dependents = 2;
            // PAYE = (38000 - (38000 * 0.0575 * 2)) * 0.25
            // PAYE = (38000 - 4370) * 0.25 = 33630 * 0.25 = 8407.50
            double expected = 8407.50;

            // Act
            double actual = calc.CalculatePAYE(grossPay, dependents);

            // Assert
            Assert.AreEqual(expected, actual);
            TestContext.WriteLine($"Expected PAYE: {expected:C}, Actual: {actual:C}");
        }

        [TestMethod]
        [TestCategory("Unit")]
        public void CalculateNetPay_ValidInputs_ReturnsCorrectNetPay()
        {
            // Arrange
            PayrollCalculator calc = new PayrollCalculator();
            double grossPay = 38000;
            double uif = 380;
            double paye = 8407.50;
            double membership = 4940;

            // Net Pay = Gross - UIF - PAYE - Membership
            // 38000 - 380 - 8407.50 - 4940 = 24272.50
            double expected = 24272.50;

            // Act
            double actual = calc.CalculateNetPay(grossPay, uif, paye, membership);

            // Assert
            Assert.AreEqual(expected, actual);
            TestContext.WriteLine($"Expected Net Pay: {expected:C}, Actual: {actual:C}");
        }
    }
}