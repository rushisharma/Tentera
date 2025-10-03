using tentera.data.RequestModels;
using tentera.data.ResponseModels;

namespace tentera.core.Lib
{
    public interface IAccountLib
    {
        ResponseModel<LoginResponse> Login(long icNum);
        ResponseModel<AddAccountResponse> AddAccount(AddAccountRequest addAccountRequest);
        ResponseModel<string> CreatePin(CreatePinRequest createPinRequest);
        ResponseModel<string> EnableBioMetric(long accountId); 
    }
}