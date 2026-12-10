using ClearBank.PaymentEngine.Api.Data;
using ClearBank.PaymentEngine.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClearBank.PaymentEngine.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly AccountDataStore _accountDataStore = new AccountDataStore();

    [HttpPost]
    public IActionResult MakePayment([FromBody] MakePaymentRequest request)
    {
        var account = _accountDataStore.GetAccount(request.DebtorAccountNumber);

        var result = new MakePaymentResult();

        result.Success = true;

        switch (request.PaymentScheme)
        {
            case PaymentScheme.Bacs:
                if (account == null)
                {
                    result.Success = false;
                }
                else if (!account.AllowedPaymentSchemes.Contains(PaymentScheme.Bacs))
                {
                    result.Success = false;
                }
                break;

            case PaymentScheme.FasterPayments:
                if (account == null)
                {
                    result.Success = false;
                }
                else if (!account.AllowedPaymentSchemes.Contains(PaymentScheme.FasterPayments))
                {
                    result.Success = false;
                }
                else if (account.Balance < request.Amount)
                {
                    result.Success = false;
                }
                break;

            case PaymentScheme.Chaps:
                if (account == null)
                {
                    result.Success = false;
                }
                else if (!account.AllowedPaymentSchemes.Contains(PaymentScheme.Chaps))
                {
                    result.Success = false;
                }
                else if (account.Status != AccountStatus.Live)
                {
                    result.Success = false;
                }
                break;
        }

        if (result.Success)
        {
            account.Balance -= request.Amount;
            _accountDataStore.UpdateAccount(account);
        }

        return Ok(result);
    }
}