using Microsoft.EntityFrameworkCore;
using tentera.data.Models;

namespace tentera.repository.Repository
{
    public class MobileValidateRepository : IMobileValidateRepository
    {
        public MobileValidate GenerateOtp(MobileValidate mobileValidate)
        {
            using (TenteraContext dbContext = new TenteraContext())
            {
                dbContext.MobileValidates.Add(mobileValidate);
                dbContext.SaveChanges();
            }
            return mobileValidate;
        }

        public Boolean IsValidOtp(long mobNum,int otp)
        {
            using (TenteraContext dbContext = new TenteraContext())
            {
                long currentEpoch = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                MobileValidate result = dbContext.MobileValidates.Where(x => x.Otp == otp && x.MobNum==mobNum && x.ValidTill > currentEpoch).FirstOrDefault();
                if (result != null)
                {
                    dbContext.MobileValidates.Remove(result);
                    dbContext.SaveChanges();
                    return true;
                }
                else
                    return false;
            }
        }
    }
}