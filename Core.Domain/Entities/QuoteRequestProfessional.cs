using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities
{
    public class QuoteRequestProfessional : BaseEntity
    {
        public int QuoteRequestId { get; set; }
        public QuoteRequest QuoteRequest { get; set; } = null!;

        public int ProfessionalProfileId { get; set; }
        public ProfessionalProfile ProfessionalProfile { get; set; } = null!;

        public QuoteRecipientStatus Status { get; set; } = QuoteRecipientStatus.Pending;

        public Quote? Quote { get; set; }
    }
}
