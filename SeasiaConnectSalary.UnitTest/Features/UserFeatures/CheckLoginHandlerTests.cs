using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using SeasiaConnectSalary.Application.Common;
using SeasiaConnectSalary.Application.Common.Interfaces;
using SeasiaConnectSalary.Application.Features.UserFeatures.CheckLoginData;
using SeasiaConnectSalary.Application.Repositories;
using SeasiaConnectSalary.Domain.Entities;


namespace SeasiaConnectSalary.UnitTest.Features.UserFeatures
{
    [TestFixture]
    public class CheckLoginHandlerTests
    {
        private Mock<IUserRepository> _userRepositoryMock;
        private Mock<ITokenGenerator> _tokenGeneratorMock;
        private Mock<IMapper> _mapperMock;
        private Mock<IConfiguration> _configurationMock;
        private Mock<ILogger<CheckLoginDataHandler>> _loggerMock;
        private Mock<IUnitOfWork> _unitOfWork;
        private CheckLoginDataHandler _handler;

        private string key;
        private string eKey;

        [SetUp]
        public void Setup()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _tokenGeneratorMock = new Mock<ITokenGenerator>();
            _unitOfWork = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _configurationMock = new Mock<IConfiguration>();
            _loggerMock = new Mock<ILogger<CheckLoginDataHandler>>();

            _configurationMock.Setup(c => c["Common:keyForEncryptionAndDecryption"])
                .Returns("G155F00CC9234D92935F6AEF3DD8DECD");
            _configurationMock.Setup(c => c["Common:eKeyForEncryptionAndDecryption"])
                .Returns("9090808080808080");

            _handler = new CheckLoginDataHandler(
                _userRepositoryMock.Object,
                _mapperMock.Object,
                _tokenGeneratorMock.Object,
                _unitOfWork.Object
            );

            key = _configurationMock.Object["Common:keyForEncryptionAndDecryption"];
            eKey = _configurationMock.Object["Common:eKeyForEncryptionAndDecryption"];
        }

        [Test]
        public async Task Handle_WhenEmailIsEmpty_ReturnsError()
        {
            var request = new CheckLoginDataRequest("", "1234");

            var result = await _handler.Handle(request, CancellationToken.None);

            Assert.That(result.Status, Is.False);
          
        }

        [Test]
        public async Task Handle_WhenUserDoesNotExist_ReturnsFailure()
        {
            var request = new CheckLoginDataRequest("notfound@test.com", "1234");
            _userRepositoryMock
                .Setup(r => r.GetByEmail(request.Email, It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null!);

            var result = await _handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.That(result.Status, Is.False);
            Assert.That(result.Message, Is.EqualTo(ResponseMessage.ErrorMessageForIncorrectEmailAndMobileNumber));
        }

        [Test]
        public async Task Handle_WhenPasswordIsEmpty_ReturnsFailure()
        {
            var fakeUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "test@test.com",
                Password = "" // Empty password
            };

            _userRepositoryMock.Setup(r => r.GetByEmail(fakeUser.Email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(fakeUser);
            _mapperMock.Setup(m => m.Map<CheckLoginDataOutPut>(fakeUser))
                .Returns(new CheckLoginDataOutPut());

            var request = new CheckLoginDataRequest("test@test.com", "1234");

            var result = await _handler.Handle(request, CancellationToken.None);

            Assert.That(result.Status, Is.False);
            Assert.That(result.Message, Is.EqualTo(ResponseMessage.ErrorMessageForIncorrectPswd));
        }

        [Test]
        public async Task Handle_WhenPasswordIsIncorrect_ReturnsFailure()
        {
            var fakeUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "test@test.com",
                Password = AesEncryptDecrypt.EncryptStringAES("1234")
            };

            _userRepositoryMock.Setup(r => r.GetByEmail(fakeUser.Email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(fakeUser);
            _mapperMock.Setup(m => m.Map<CheckLoginDataOutPut>(fakeUser))
                .Returns(new CheckLoginDataOutPut());

            var request = new CheckLoginDataRequest("test@test.com", "wrongPassword");

            var result = await _handler.Handle(request, CancellationToken.None);

            Assert.That(result.Status, Is.False);
            Assert.That(result.Message, Is.EqualTo(ResponseMessage.ErrorMessageForIncorrectPswd));
        }

        [Test]
        public async Task Handle_WhenCredentialsAreValid_ReturnsSuccess()
        {
            var password = "1234";
            var fakeUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "test@test.com",
                Password = AesEncryptDecrypt.EncryptStringAES(password),
            };

            var mappedData = new CheckLoginDataOutPut
            {
                Email = fakeUser.Email
            };

            _userRepositoryMock.Setup(r => r.GetByEmail(fakeUser.Email, It.IsAny<CancellationToken>()))
                .ReturnsAsync(fakeUser);
            _mapperMock.Setup(m => m.Map<CheckLoginDataOutPut>(fakeUser))
                .Returns(mappedData);
            _tokenGeneratorMock.Setup(t => t.GenerateJWTToken(fakeUser))
                .Returns(("fake-token", DateTime.UtcNow.AddHours(1)));

            var request = new CheckLoginDataRequest(fakeUser.Email, password);

            var result = await _handler.Handle(request, CancellationToken.None);

            Assert.That(result.Status, Is.True);
            Assert.That(result.Data.Token, Is.EqualTo("fake-token"));
        }
    }
}
