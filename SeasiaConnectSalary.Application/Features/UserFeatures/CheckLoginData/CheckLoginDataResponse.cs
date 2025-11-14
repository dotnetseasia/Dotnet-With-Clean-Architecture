using SeasiaConnectSalary.Application.Common;

namespace SeasiaConnectSalary.Application.Features.UserFeatures.CheckLoginData
{
    public sealed record CheckLoginDataResponse : ApiResponse
    {

    }
    public class CheckLoginDataOutPut
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Token { get; set; }
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public string ProfileImagePath { get; set; }
        public string MCNumber { get; set; }
        public bool IsEmailVerified { get; set; }
        public string FcmToken { get; set; }
        public string SocialId { get; set; }
        public string MobileNumber { get; set; }
        public string CountryCode { get; set; }
        public string LicenseNumberPlate { get; set; }
        public string iso { get; set; }
        public bool IsPasswordChanged { get; set; }
        public bool? IsTermsAndConditionsAccepted { get; set; }
    }
}
