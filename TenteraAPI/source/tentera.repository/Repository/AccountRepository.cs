using tentera.data.Models;

namespace tentera.repository.Repository
{
    public class AccountRepository : IAccountRepository
    {

        public Account Login(long icNum)
        {
            Account accountObj;
            using (TenteraContext dbContext = new TenteraContext())
                accountObj = dbContext.Accounts.Where(x => x.IcNum == icNum).FirstOrDefault();
            return accountObj;
        }

        public Account AddAccount(Account accountObj)
        {
            using (TenteraContext dbContext = new TenteraContext())
            {
                dbContext.Accounts.Add(accountObj);
                dbContext.SaveChanges();
            }
            return accountObj;
        }

        public Account CreatePin(long accountId, int pin)
        {
            Account accountObj;
            using (TenteraContext dbContext = new TenteraContext())
            {
                accountObj = dbContext.Accounts.Where(x => x.Id == accountId).FirstOrDefault();
                if (accountObj != null)
                {
                    accountObj.Pin = pin;
                    dbContext.SaveChanges();
                }
            }
            return accountObj;
        }

        public Account EnableBioMetric(long accountId)
        {
            Account accountObj;           
            using (TenteraContext dbContext = new TenteraContext())
            {
                accountObj = dbContext.Accounts.Where(x => x.Id == accountId).FirstOrDefault();
                if (accountObj != null)
                {
                    accountObj.IsBiometric = true;
                    dbContext.SaveChanges();
                }
            }
            return accountObj;
        }
    }
}