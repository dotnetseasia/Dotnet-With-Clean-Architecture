using AutoMapper;
using SeasiaConnectSalary.Domain.Entities;

namespace SeasiaConnectSalary.Application.Features.UserFeatures.CheckLoginData
{
    public sealed class CheckLoginDataMapper : Profile
    {
        public CheckLoginDataMapper()
        {
            CreateMap<User, CheckLoginDataOutPut>()
                ;
        }
    }
}
