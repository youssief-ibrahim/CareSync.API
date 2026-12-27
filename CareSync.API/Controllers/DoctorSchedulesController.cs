using CareSync.Application.DTOs.DoctorSchedule;
using CareSync.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareSync.API.Controllers
{
    public class DoctorSchedulesController : BaseController
    {
        private readonly IDoctorScheduleService doctorScheduleService;

        public DoctorSchedulesController(IDoctorScheduleService doctorScheduleService)
        {
            this.doctorScheduleService = doctorScheduleService;
        }

        [HttpGet("doctor/{doctorId:int}")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var result = await doctorScheduleService.GetByDoctorIdAsync(doctorId, User);
            return HandleResult(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await doctorScheduleService.GetByIdAsync(id, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateDoctorScheduleDto dto)
        {
            var result = await doctorScheduleService.CreateAsync(dto, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CreateOrUpdateDoctorScheduleDto dto)
        {
            var result = await doctorScheduleService.UpdateAsync(id, dto, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await doctorScheduleService.DeleteAsync(id, User);
            return HandleResult(result);
        }
    }
}
