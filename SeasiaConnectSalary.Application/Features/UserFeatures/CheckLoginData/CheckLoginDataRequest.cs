using MediatR;

namespace SeasiaConnectSalary.Application.Features.UserFeatures.CheckLoginData
{
    public sealed record CheckLoginDataRequest(string Email, string Password) : IRequest<CheckLoginDataResponse>;

}
