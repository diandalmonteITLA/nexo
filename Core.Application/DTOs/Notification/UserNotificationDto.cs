namespace Core.Application.DTOs.Notification
{
    public class UserNotificationDto
    {
        public int Id { get; set; }
        public int? ServiceRequestId { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
