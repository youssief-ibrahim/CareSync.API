using System.ComponentModel.DataAnnotations;

namespace CareSync.Application.Params
{
    public class DoctorParams
    {
        public string? Name { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid department ID.")]
        public int? DepartmentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid specialty ID.")]
        public int? SpecialtyId { get; set; }

        public bool? IsAvailable { get; set; }
    }
}
