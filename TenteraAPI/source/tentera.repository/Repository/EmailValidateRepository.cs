using tentera.data.Models;

namespace tentera.repository.Repository
{
    public class EmailValidateRepository : IEmailValidateRepository
    {
        public EmailValidate GenerateOtp(EmailValidate emailValidate)
        {
            using (TenteraContext dbContext = new TenteraContext())
            {
                dbContext.EmailValidates.Add(emailValidate);
                dbContext.SaveChanges();
            }
            return emailValidate;
        }
        
        public Boolean IsValidOtp(string email,int otp)
        {
            using (TenteraContext dbContext = new TenteraContext())
            {
                long currentEpoch = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                EmailValidate result = dbContext.EmailValidates.Where(x => x.Otp == otp && x.Email==email && x.ValidTill > currentEpoch).FirstOrDefault();
                if (result != null)
                {
                    dbContext.EmailValidates.Remove(result);
                    dbContext.SaveChanges();
                    return true;
                }
                else
                    return false;
            }
        }
    }
}