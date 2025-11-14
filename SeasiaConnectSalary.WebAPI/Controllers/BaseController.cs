// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Mvc;
using SeasiaConnectSalary.Application.Common.Exceptions;
using SeasiaConnectSalary.Application.Common;
using SeasiaConnectSalary.Application.Common.Interfaces;

namespace SeasiaConnectSalary.WebAPI.Controllers
{
    [ApiController]
    public abstract class BaseController<T> : ControllerBase where T : BaseController<T>
    {
        private ILogger<T> _logger;
        protected ILogger<T> Logger => _logger ?? (_logger = HttpContext.RequestServices.GetService<ILogger<T>>());

        private readonly ITokenGenerator _tokenGenerator;

        public BaseController(ITokenGenerator tokenGenerator)
        {
            _tokenGenerator = tokenGenerator;
        }

        protected BadRequestObjectResult ErrorHandling(Exception ex, string requestJson)
        {
            _logger = _logger ?? (_logger = HttpContext.RequestServices.GetService<ILogger<T>>());
            Guid? driverId;
            Utility utility = new Utility();
            string userId = _tokenGenerator.GetUserId();
            if (userId == null)
            {
                driverId = null;
            }
            else
            {
                driverId = Guid.Parse(userId);
            }

            string apiUrl = $"{HttpContext.Request.Method} {HttpContext.Request.Path}";
            utility.LogErrorData(ex, _logger, requestJson, driverId, apiUrl);
            if (ex.GetType() == typeof(BadRequestException))
            {
                BadRequestException exception = (BadRequestException)ex;
                if (exception.Errors.Count() > 0)
                {
                    string message = string.Join(",", exception.Errors);
                    return BadRequest(new
                    {
                        Message = message,
                        StackTrace = ex.StackTrace,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return BadRequest(new
            {
                Message = "Something went wrong",
                StackTrace = ex.StackTrace,
                ErrorMessage = ex.Message
            });
        }
    }


}
