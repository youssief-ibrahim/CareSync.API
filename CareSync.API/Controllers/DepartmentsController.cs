using CareSync.Application.DTOs.Department;
using CareSync.API.DTOs;
using CareSync.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareSync.API.Controllers
{
    public class DepartmentsController : BaseController
    {
        private readonly IDepartmentService departmentService;
        private readonly IImageService imageService;

        public DepartmentsController(IDepartmentService departmentService, IImageService imageService)
        {
            this.departmentService = departmentService;
            this.imageService = imageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments = await departmentService.GetAllAsync();

            return Ok(departments);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await departmentService.GetByIdAsync(id);

            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}/edit")]
        public async Task<IActionResult> GetForEdit(int id)
        {
            var result = await departmentService.GetForEditAsync(id);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:int}/image")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadImage(int id, [FromForm] UploadImageDto dto)
        {
            using var stream = dto.Image.OpenReadStream();
            var result = await imageService.UploadDepartmentImageAsync(id, stream, dto.Image.FileName, dto.Image.Length);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateDepartmentDto dto)
        {
            var result = await departmentService.CreateAsync(dto);

            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CreateOrUpdateDepartmentDto dto)
        {
            var result = await departmentService.UpdateAsync(id, dto);

            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await departmentService.DeleteAsync(id);

            return HandleResult(result);
        }
    }
}
