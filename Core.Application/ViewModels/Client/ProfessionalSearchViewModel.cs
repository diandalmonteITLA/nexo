using Core.Domain.Enums;

namespace Core.Application.ViewModels.Client
{
    public class ProfessionalSearchViewModel
    {
        public string? Query { get; init; }
        public Specialty? Category { get; init; }
        public IReadOnlyList<ProfessionalSummaryViewModel> Results { get; init; } = [];
    }
}
