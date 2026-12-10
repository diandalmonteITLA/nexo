using System.ComponentModel.DataAnnotations;

using System.Reflection;

namespace Core.Domain.Enums
{
    public enum Specialty
    {
        [Display(Name = "Sin especialidad indicada")]
        None = 0,

        [Display(Name = "Plomería")]
        Plumbing = 1,

        [Display(Name = "Electricidad")]
        Electrical = 2,

        [Display(Name = "Carpintería")]
        Carpentry = 3,

        [Display(Name = "Limpieza")]
        HomeCleaning = 4,

        [Display(Name = "Mecánica")]
        AutomotiveRepair = 5,

        [Display(Name = "Jardinería")]
        Gardening = 6,

        [Display(Name = "Tapicería")]
        Upholstery = 7,

        [Display(Name = "Ebanistería")]
        Cabinetmaking = 8,

        [Display(Name = "Otro")]
        Other = 99
    }

    public static class SpecialtyExtensions
    {
        public static string GetDisplayName(this Specialty specialty)
        {
            return typeof(Specialty).GetField(specialty.ToString())?
                .GetCustomAttribute<DisplayAttribute>()?.GetName()
                ?? "Sin especialidad indicada";
        }
    }
}
