using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
using SeasiaConnectSalary.Application.Common.Interfaces;
using SeasiaConnectSalary.Application.Features.UserFeatures.CheckLoginData;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace SeasiaConnectSalary.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class UserController : BaseController<UserController>
{
    private readonly IMediator _mediator;
    private readonly ILogger<UserController> _logger;
    private readonly IConfiguration _configuration;
    private IHostingEnvironment _environment;
    private readonly ITokenGenerator _tokenGenerator;
    public UserController(IMediator mediator, ILogger<UserController> logger, IConfiguration configuration, IHostingEnvironment hostingEnvironment, ITokenGenerator tokenGenerator) : base(tokenGenerator)
    {
        _mediator = mediator;
        _logger = logger;
        _configuration = configuration;
        _environment = hostingEnvironment;
        _tokenGenerator = tokenGenerator;
    }


    /// <summary>
    /// For User Login 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<CheckLoginDataResponse>> Login(CheckLoginDataRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _mediator.Send(request, cancellationToken);
            if (response.Status)
                return Ok(response);
            else
                return BadRequest(new { Message = response.Message });
        }
        catch (Exception ex)
        {
            string requestJson = JsonConvert.SerializeObject(request);
            return ErrorHandling(ex, requestJson);
        }
    }
}