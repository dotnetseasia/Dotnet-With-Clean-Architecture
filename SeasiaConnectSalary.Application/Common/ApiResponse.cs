namespace SeasiaConnectSalary.Application.Common
{
    public record class ApiResponse
    {
        public string Message { get; set; }
        public bool Status { get; set; }
        public dynamic Data { get; set; }

        public dynamic NotificationData { get; set; }
    }
}
