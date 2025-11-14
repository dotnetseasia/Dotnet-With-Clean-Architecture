using SeasiaConnectSalary.Application.Repositories;
using SeasiaConnectSalary.Domain.Entities;
using SeasiaConnectSalary.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace SeasiaConnectSalary.Persistence.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(DataContext context) : base(context)
    {
    }

    public Task<User> GetByEmail(string email, CancellationToken cancellationToken)
    {
        return Context.tblUsers.Where(a => a.IsDeleted == false)
            .Include(s => s.Role)
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }
    public Task<User> GetUserDetailsById(Guid Id, CancellationToken cancellationToken)
    {
        return Context.tblUsers.Include(x => x.Role).FirstOrDefaultAsync(x => x.Id == Id, cancellationToken);
    }


    public async Task<User> EmailIdExistsAsync(string email, CancellationToken cancellationToken)
    {
        return await Context.tblUsers
            .Where(a => a.Email.ToLower() == email.ToLower())
            .FirstOrDefaultAsync(cancellationToken);
    }

}