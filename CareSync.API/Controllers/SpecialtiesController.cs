using CareSync.Application.DTOs.Specialty;
using CareSync.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareSync.API.Controllers
{
    public class SpecialtiesController : BaseController
    {
        private readonly ISpecialtyService specialtyService;

        public SpecialtiesController(ISpecialtyService specialtyService)
        {
            this.specialtyService = specialtyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var specialties = await specialtyService.GetAllAsync();

            return Ok(specialties);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await specialtyService.GetByIdAsync(id);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}/edit")]
        public async Task<IActionResult> GetForEdit(int id)
        {
            var result = await specialtyService.GetForEditAsync(id);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateSpecialtyDto dto)
        {
            var result = await specialtyService.CreateAsync(dto);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CreateOrUpdateSpecialtyDto dto)
        {
            var result = await specialtyService.UpdateAsync(id, dto);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await specialtyService.DeleteAsync(id);
            return HandleResult(result);
        }
    }
}