// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using SeasiaConnectSalary.Application.Repositories;

namespace SeasiaConnectSalary.Application.Common
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtMiddleware> _logger;
        //private readonly IUserRepository _userRepository;


        public JwtMiddleware(
            RequestDelegate next,
            IConfiguration configuration,
            ILogger<JwtMiddleware> logger
           // ,IUserRepository userRepository
           )
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
            // _userRepository = userRepository;
        }

        public async Task Invoke(HttpContext context, IUserRepository userRepository)
        {
            try
            {
                var authorizationHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                if (!string.IsNullOrEmpty(authorizationHeader))
                {
                    string token = authorizationHeader.Trim();

                    string userId = ValidateToken(token, context);

                    string path = context.Request.Path;

                    if (!string.IsNullOrEmpty(userId))
                    {
                        context.Items["User"] = userId;
                    }
                    else
                    {
                        context.Items["User"] = null;
                        context.Request.Headers["Authorization"] = string.Empty;
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    }
                }
                await _next(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex}");

                // Handle the exception and send a response
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("An unexpected error occurred. Please try again later.");
            }
        }

        public string ValidateToken(string token, HttpContext context)
        {
            string userId = string.Empty;
            string removeBerear = token.Replace("Bearer ", "").Replace("bearer ", "");

            string path = context.Request.Path.ToString();
            context.Request.Headers["Authorization"] = "bearer " + removeBerear;
            ClaimsPrincipal principal = GetPrincipal(removeBerear);
            if (principal == null)
                return null;

            try
            {
                userId = principal.FindFirst("jti")?.ToString().Substring(4);
                return userId;
            }
            catch (NullReferenceException)
            {
                return null;
            }



        }
        public ClaimsPrincipal GetPrincipal(string token)
        {
            try
            {
                token = token.Replace("Bearer ", "").Replace("bearer ", "");
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwtToken = (JwtSecurityToken)tokenHandler.ReadToken(token);
                if (jwtToken == null)
                    return null;

                byte[] key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

                TokenValidationParameters parameters = new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _configuration["Jwt:Issuer"],
                    RequireExpirationTime = false,
                };
                SecurityToken securityToken;
                ClaimsPrincipal principal = tokenHandler.ValidateToken(token,
                      parameters, out securityToken);
                return principal;
            }


            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
