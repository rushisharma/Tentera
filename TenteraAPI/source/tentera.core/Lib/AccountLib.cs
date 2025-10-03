using AutoMapper;
using tentera.core.Helper;
using tentera.data.Models;
using tentera.data.RequestModels;
using tentera.data.ResponseModels;
using tentera.repository.Repository;

namespace tentera.core.Lib
{
    public class AccountLib : IAccountLib
    {
        private readonly IMapper _mapper;
        private readonly IAccountRepository _accountRepository;
        private readonly IOtpHelper _otpHelper;
        public AccountLib(IMapper mapper, IAccountRepository accountRepository, IOtpHelper otpHelper)
        {
            _mapper = mapper;
            _accountRepository = accountRepository;
            _otpHelper = otpHelper;
        }

        public ResponseModel<LoginResponse> Login(long icNum)
        {
            Account account = _accountRepository.Login(icNum);
            if (account != null)
            {
                _otpHelper.GenerateEmailOtp(account.Email);
                _otpHelper.GenerateMobileOtp(account.MobNum);
                return ResponseModel<LoginResponse>.Success(_mapper.Map<LoginResponse>(account), "Logedin succesufully");
            }
            else
                return ResponseModel<LoginResponse>.Error("Account dose not exist, please do registration first.");
        }
        public ResponseModel<AddAccountResponse> AddAccount(AddAccountRequest addAccountRequest)
        {
            Account accountReq = _mapper.Map<Account>(addAccountRequest);
            Account accountResp = _accountRepository.AddAccount(accountReq);
            AddAccountResponse addAccountResponse = _mapper.Map<AddAccountResponse>(accountResp);

            ResponseModel<AddAccountResponse> response = ResponseModel<AddAccountResponse>.Success(addAccountResponse);
            _otpHelper.GenerateEmailOtp(addAccountResponse.Email);
            _otpHelper.GenerateMobileOtp(addAccountRequest.MobNum);

            return response;
        }

        public ResponseModel<string> CreatePin(CreatePinRequest createPinRequest)
        {
            if (_accountRepository.CreatePin(createPinRequest.AccountId, createPinRequest.Pin) != null)
                return ResponseModel<string>.Success("Pin created");
            else
                return ResponseModel<string>.Error("Error in pin creation");
        }

        public ResponseModel<string> EnableBioMetric(long accountId)
        {
            if (_accountRepository.EnableBioMetric(accountId) != null)
                return ResponseModel<string>.Success("Biometric enabled.");
            else
                return ResponseModel<string>.Error("Error in enable biometric");
        }
    }
}