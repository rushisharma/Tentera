using tentera.data.Models;

namespace tentera.repository.Repository
{
    public interface IEmailValidateRepository
    {
        EmailValidate GenerateOtp(EmailValidate emailValidate);
        Boolean IsValidOtp(string email,int otp);
    }
}