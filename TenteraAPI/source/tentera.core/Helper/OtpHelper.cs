
using tentera.data.Models;
using tentera.repository.Repository;

namespace tentera.core.Helper
{
    public class OtpHelper : IOtpHelper
    {
        private readonly IEmailValidateRepository _emailValidateRepository;
        private readonly IMobileValidateRepository _mobileValidateRepository;
        public OtpHelper(IEmailValidateRepository emailValidateRepository, IMobileValidateRepository mobileValidateRepository)
        {
            _emailValidateRepository = emailValidateRepository;
            _mobileValidateRepository = mobileValidateRepository;
        }
        public void GenerateMobileOtp(long mobNum)
        {
            Random random = new Random();
            int fourDigitCode = random.Next(1000, 10000);
            MobileValidate mobileValidate = new MobileValidate
            {
                MobNum = mobNum,
                Otp = fourDigitCode,
                ValidTill = DateTimeOffset.UtcNow.Add(TimeSpan.FromMinutes(5)).ToUnixTimeMilliseconds()
            };
            _mobileValidateRepository.GenerateOtp(mobileValidate);

            // Add code for send otp on mobile
        }
        public void GenerateEmailOtp(string email)
        {
            Random random = new Random();
            int fourDigitCode = random.Next(1000, 10000);
            EmailValidate emailValidate = new EmailValidate
            {
                Email = email,
                Otp = fourDigitCode,
                ValidTill = DateTimeOffset.UtcNow.Add(TimeSpan.FromMinutes(5)).ToUnixTimeMilliseconds()
            };
            _emailValidateRepository.GenerateOtp(emailValidate);

            //Add code for send otp on email
        }
        public ResponseModel<Boolean> IsValidMobileOtp(VerifyMobileOtpRequest verifyMobileOtpRequest)
        {
            if (_mobileValidateRepository.IsValidOtp(verifyMobileOtpRequest.MobNum,verifyMobileOtpRequest.Otp) == true)
                return ResponseModel<Boolean>.Success(true);
            else
                return ResponseModel<Boolean>.Error("Incorrect OTP");
        } 
        public ResponseModel<Boolean> IsValidEmailOtp(VerifyEmailOtpRequest verifyEmailOtpRequest)
        {
            if (_emailValidateRepository.IsValidOtp(verifyEmailOtpRequest.Email,verifyEmailOtpRequest.Otp) == true)
                return ResponseModel<Boolean>.Success(true);
            else
                return ResponseModel<Boolean>.Error("Incorrect OTP");
        }          
    }
}