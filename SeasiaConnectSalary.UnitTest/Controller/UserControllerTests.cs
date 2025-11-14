// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting; // <-- changed to IHostingEnvironment
using Moq;
using Newtonsoft.Json;
using SeasiaConnectSalary.Application.Common.Interfaces;
using SeasiaConnectSalary.Application.Features.UserFeatures.CheckLoginData;
using SeasiaConnectSalary.WebAPI.Controllers;

namespace TruckLotParking.Tests.Controller
{
    [TestFixture]
    public class UserControllerTests
    {
        private Mock<IMediator> _mediatorMock;
        private Mock<ILogger<UserController>> _loggerMock;
        private Mock<IConfiguration> _configurationMock;
        private Mock<IHostingEnvironment> _environmentMock; // <-- use IHostingEnvironment to match controller
        private Mock<ITokenGenerator> _tokenGeneratorMock;

        private UserController _controller;

        [SetUp]
        public void Setup()
        {
            _mediatorMock = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<UserController>>();
            _configurationMock = new Mock<IConfiguration>();
            _environmentMock = new Mock<IHostingEnvironment>();
            _tokenGeneratorMock = new Mock<ITokenGenerator>();

            _controller = new UserController(
                _mediatorMock.Object,
                _loggerMock.Object,
                _configurationMock.Object,
                _environmentMock.Object,
                _tokenGeneratorMock.Object
            );

            // ✅ Fake service provider for HttpContext.RequestServices
            var serviceProvider = new ServiceCollection()
                .AddSingleton(_loggerMock.Object)
                .BuildServiceProvider();

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    RequestServices = serviceProvider
                }
            };
        }

        [Test]
        public async Task Login_WhenResponseStatusIsTrue_ReturnsOk()
        {
            // Arrange
            var request = new CheckLoginDataRequest(
                Email: "test@test.com",
                Password: "1234"
            );

            var response = new CheckLoginDataResponse
            {
                Status = true,
                Message = "Success"
            };

            _mediatorMock
                .Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var actionResult = await _controller.Login(request, CancellationToken.None);

            // Assert
            var okResult = actionResult.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));

            var value = okResult.Value as CheckLoginDataResponse;
            Assert.That(value, Is.Not.Null);
            Assert.That(value.Status, Is.True);
            Assert.That(value.Message, Is.EqualTo("Success"));
        }

        [Test]
        public async Task Login_WhenResponseStatusIsFalse_ReturnsBadRequest()
        {
            // Arrange
            var request = new CheckLoginDataRequest(
                Email: "test@test.com",
                Password: "wrong"
            );

            var response = new CheckLoginDataResponse
            {
                Status = false,
                Message = "Invalid credentials"
            };

            _mediatorMock
                .Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            // Act
            var actionResult = await _controller.Login(request, CancellationToken.None);

            // Assert
            var badRequestResult = actionResult.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));

            var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(
                 JsonConvert.SerializeObject(badRequestResult.Value)
            );

            Assert.That(dict["Message"], Is.EqualTo("Invalid credentials"));
        }

        [Test]
        public async Task Login_WhenExceptionThrown_ReturnsError()
        {
            // Arrange
            var request = new CheckLoginDataRequest(
                Email: "test@test.com",
                Password: "1234"
            );

            _mediatorMock
                .Setup(m => m.Send(request, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Something went wrong"));

            // Act
            var actionResult = await _controller.Login(request, CancellationToken.None);

            // Assert
            var objectResult = actionResult.Result as ObjectResult;
            Assert.That(objectResult, Is.Not.Null);
            Assert.That(objectResult.StatusCode, Is.GreaterThanOrEqualTo(400));
        }
    }
}
