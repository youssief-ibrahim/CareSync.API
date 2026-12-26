using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareSync.Application.DTOs.Department
{
    public class CreateOrUpdateDepartmentDto
    {
        [Required(ErrorMessage = "Department name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        public string? PictureUrl { get; set; }
    }
}
