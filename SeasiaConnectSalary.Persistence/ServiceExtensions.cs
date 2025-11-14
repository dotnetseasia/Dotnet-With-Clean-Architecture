using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SeasiaConnectSalary.Application.Common.Interfaces;
using SeasiaConnectSalary.Application.Repositories;
using SeasiaConnectSalary.Persistence.Context;
using SeasiaConnectSalary.Persistence.Repositories;
using SeasiaConnectSalary.Persistence.Services;
using SendGrid;

namespace SeasiaConnectSalary.Persistence;

public static class ServiceExtensions
{
    public static void ConfigurePersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        string sendGridApiKey = configuration["EmailConfiguration:SendGridApiKey"];
        services.AddDbContext<DataContext>(opt => opt.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITokenGenerator, TokenGenerator>();
        services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
        services.AddSingleton<ISendGridClient>(new SendGridClient(sendGridApiKey));


    }
}