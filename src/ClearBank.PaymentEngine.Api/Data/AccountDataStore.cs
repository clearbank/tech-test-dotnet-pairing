using ClearBank.PaymentEngine.Api.Models;

namespace ClearBank.PaymentEngine.Api.Data
{
    public class AccountDataStore
    {
        public Account? GetAccount(string accountNumber)
        {
            // Access database to retrieve account, code removed for brevity
            return new Account();
        }

        public void UpdateAccount(Account account)
        {
            // Update account in database, code removed for brevity
        }
    }
}
