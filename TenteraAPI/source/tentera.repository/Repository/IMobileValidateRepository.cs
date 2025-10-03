using tentera.data.Models;

namespace tentera.repository.Repository
{
    public interface IMobileValidateRepository
    {
        MobileValidate GenerateOtp(MobileValidate mobileValidate);
        Boolean IsValidOtp(long mobNum,int otp);
    }
}