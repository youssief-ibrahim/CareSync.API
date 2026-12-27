using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareSync.Application.DTOs.Specialty
{
    public class CreateOrUpdateSpecialtyDto
    {
        [Required(ErrorMessage = "Specialty name is required.")]
        [MaxLength(100)]
        public string NameAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialty name is required.")]
        [MaxLength(100)]
        public string NameEn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [MaxLength(1000)]
        public string DescriptionAr { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [MaxLength(1000)]
        public string DescriptionEn { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Invalid department ID.")]
        public int DepartmentId { get; set; }
    }
}
