using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using tentera.core.Helper;
using tentera.core.Lib;
using tentera.data.RequestModels;
using tentera.data.ResponseModels;

namespace tentera.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountLib _accountLib;
        private readonly IOtpHelper _otpHelper;
        public AccountController(IAccountLib accountLib, IOtpHelper otpHelper)
        {
            _accountLib = accountLib;
            _otpHelper = otpHelper;
        }
        [HttpPost("login/{icNum}")]
        public ResponseModel<LoginResponse> Login(long icNum)
        {            
            return _accountLib.Login(icNum);
        }
        [HttpPost]
        public ResponseModel<AddAccountResponse> AddAccount([FromBody] AddAccountRequest addAccountRequest)
        {
            return _accountLib.AddAccount(addAccountRequest);
        }

        [HttpPost("VarifyMobileOtp")]
        public ResponseModel<Boolean> IsValidMobileOtp([FromBody] VerifyMobileOtpRequest verifyMobileOtpRequest)
        {
            return _otpHelper.IsValidMobileOtp(verifyMobileOtpRequest);
        }

        [HttpPost("VerifyEmailOtp")]
        public ResponseModel<Boolean> IsValidEmailOtp([FromBody] VerifyEmailOtpRequest verifyEmailOtpRequest)
        {
            return _otpHelper.IsValidEmailOtp(verifyEmailOtpRequest);
        }

        [HttpPost("createPin")]
        public ResponseModel<string> CreatePin([FromBody] CreatePinRequest createPinRequest)
        {
            return _accountLib.CreatePin(createPinRequest);
        }

        [HttpPost("enableBiometric/{accountId}")]
        public ResponseModel<string> CreatePin(long accountId)
        {            
            return _accountLib.EnableBioMetric(accountId);
        }
    }
}
