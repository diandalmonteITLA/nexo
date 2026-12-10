using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;

namespace Core.Domain.Entities
{
    /// <summary>
    /// Notificación en la plataforma dirigida a un usuario (por ejemplo, al cliente cuando
    /// cambia el estado de su solicitud).
    /// </summary>
    public class UserNotification : BaseEntity
    {
        [Required]
        [MaxLength(450)]
        public string UserId { get; set; } = string.Empty;

        public int? ServiceRequestId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }
    }
}
