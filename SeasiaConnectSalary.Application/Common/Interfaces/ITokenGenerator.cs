using SeasiaConnectSalary.Domain.Entities;

namespace SeasiaConnectSalary.Application.Common.Interfaces
{
    public interface ITokenGenerator
    {
        public (string token, DateTimeOffset expirationTime) GenerateJWTToken(User user);

        public string GetUserId();

        public string GenerateRefreshUserToken();
    }
}
