using CareSync.Application.DTOs.Doctor;
using CareSync.Application.IServices;
using CareSync.Application.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareSync.API.Controllers
{
    public class DoctorsController : BaseController
    {
        private readonly IDoctorService doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            this.doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DoctorParams doctorParams)
        {
            var doctors = await doctorService.GetAllAsync(doctorParams);

            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await doctorService.GetByIdAsync(id);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateDoctorDto dto)
        {
            var result = await doctorService.CreateAsync(dto);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto)
        {
            var result = await doctorService.UpdateAsync(id, dto);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await doctorService.DeleteAsync(id);
            return HandleResult(result);
        }
    }
}
