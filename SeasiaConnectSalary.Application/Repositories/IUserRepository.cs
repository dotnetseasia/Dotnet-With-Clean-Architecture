using SeasiaConnectSalary.Domain.Entities;

namespace SeasiaConnectSalary.Application.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User> GetByEmail(string email, CancellationToken cancellationToken);
    
}