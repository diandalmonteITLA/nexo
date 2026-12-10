using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;

namespace Core.Domain.Entities
{
    public class Notification : BaseEntity
    {
        [Required, MaxLength(450)]
        public string UserId { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }
    }
}
