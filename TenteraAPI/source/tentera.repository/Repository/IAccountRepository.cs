using tentera.data.Models;

namespace tentera.repository.Repository
{
    public interface IAccountRepository
    {
        Account Login(long icNum);
        Account AddAccount(Account accountObj);
        Account CreatePin(long accountId, int pin);
        Account EnableBioMetric(long accountId);
    }
}