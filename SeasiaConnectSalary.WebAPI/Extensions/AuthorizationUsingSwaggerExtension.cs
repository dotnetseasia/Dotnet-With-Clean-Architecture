using Microsoft.OpenApi.Models;

namespace SeasiaConnectSalary.WebAPI.Extensions
{
    public static class AuthorizationUsingSwaggerExtension
    {
        public static void ConfigureAuthorizationUsingSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                // To enable authorization using swagger (Jwt)
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer {token}\"",
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                   {
                      new OpenApiSecurityScheme
                      {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                      },
                        new string[] { }
                   }
                });

            });

        }
    }
}
