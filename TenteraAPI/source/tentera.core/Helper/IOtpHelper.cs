
namespace tentera.core.Helper
{
    public interface IOtpHelper
    {
        void GenerateMobileOtp(long mobNum);
        void GenerateEmailOtp(string email);
        ResponseModel<Boolean> IsValidMobileOtp(VerifyMobileOtpRequest verifyMobileOtpRequest);
        ResponseModel<Boolean> IsValidEmailOtp(VerifyEmailOtpRequest verifyEmailOtpRequest);
    }
}