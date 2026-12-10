using ClearBank.PaymentEngine.Api.Controllers;
using ClearBank.PaymentEngine.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace ClearBank.PaymentEngine.Tests
{
    public class PaymentControllerTests
    {
        [Fact]
        public void MakePayment_Bacs_AccountDoesNotAllowBacs_Fails()
        {
            // Arrange
            var service = new PaymentController();

            // Act
            var result = service.MakePayment(CreateRequest(PaymentScheme.Bacs));

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<MakePaymentResult>(ok.Value);
            Assert.False(body.Success);
        }

        [Fact]
        public void MakePayment_FasterPayments_AccountDoesNotAllowFasterPayments_Fails()
        {
            // Arrange
            var service = new PaymentController();

            // Act
            var result = service.MakePayment(CreateRequest(PaymentScheme.FasterPayments));

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<MakePaymentResult>(ok.Value);
            Assert.False(body.Success);
        }

        [Fact]
        public void MakePayment_Chaps_AccountDoesNotAllowChaps_Fails()
        {
            // Arrange
            var service = new PaymentController();

            // Act
            var result = service.MakePayment(CreateRequest(PaymentScheme.Chaps));

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var body = Assert.IsType<MakePaymentResult>(ok.Value);
            Assert.False(body.Success);
        }

        private static MakePaymentRequest CreateRequest(
            PaymentScheme scheme,
            decimal amount = 100m,
            string debtorAccountNumber = "12345") => new MakePaymentRequest
        {
            DebtorAccountNumber = debtorAccountNumber,
            Amount = amount,
            PaymentScheme = scheme
        };
    }
}