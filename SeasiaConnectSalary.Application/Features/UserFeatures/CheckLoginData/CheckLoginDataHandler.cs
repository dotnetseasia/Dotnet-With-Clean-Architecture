using AutoMapper;
using MediatR;
using SeasiaConnectSalary.Application.Common;
using SeasiaConnectSalary.Application.Common.Interfaces;
using SeasiaConnectSalary.Application.Repositories;

namespace SeasiaConnectSalary.Application.Features.UserFeatures.CheckLoginData
{
    public sealed class CheckLoginDataHandler : IRequestHandler<CheckLoginDataRequest, CheckLoginDataResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ITokenGenerator _tokenGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public CheckLoginDataHandler(IUserRepository userRepository, IMapper mapper, ITokenGenerator tokenGenerator, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _tokenGenerator = tokenGenerator;
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// To check the Login Credentials
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<CheckLoginDataResponse> Handle(CheckLoginDataRequest request, CancellationToken cancellationToken)
        {
            var userData = await _userRepository.GetByEmail(request.Email, cancellationToken);
            CheckLoginDataResponse result = new CheckLoginDataResponse();
            var data = _mapper.Map<CheckLoginDataOutPut>(userData);
            if (userData != null)
            {
                string decryptPassword =  AesEncryptDecrypt.DecryptStringAES(userData.Password);
                if (request.Password == decryptPassword)
                {
                    var tokenData = _tokenGenerator.GenerateJWTToken(userData);
                    data.Token = tokenData.token;
                    result.Status = true;
                    result.Data = data;
                    return result;
                }
                else
                {
                    result.Status = false;
                }
                return new CheckLoginDataResponse { Message = "System cannot find the combination of this Username and Password. Please try again." };
            }
            return new CheckLoginDataResponse { Message = "System cannot find the combination of this Username and Password. Please try again." };
        }
    }
}
