using AutoMapper;
using tentera.data.Models;
using tentera.data.RequestModels;
using tentera.data.ResponseModels;


namespace tentera.core.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        { 
            CreateMap<Account, LoginResponse>();            
            CreateMap<AddAccountRequest, Account>();            
            CreateMap<Account, AddAccountResponse>();
        }
    }
}