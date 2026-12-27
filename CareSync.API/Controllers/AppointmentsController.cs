using CareSync.Application.DTOs.Appointment;
using CareSync.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace CareSync.API.Controllers
{
    public class AppointmentsController : BaseController
    {
        private readonly IAppointmentService appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            this.appointmentService = appointmentService;
        }

        [AllowAnonymous]
        [HttpGet("available-slots")]
        public async Task<IActionResult> GetAvailableSlots(
            [FromQuery, Range(1, int.MaxValue)] int doctorId, [FromQuery, BindRequired] DateOnly date)
        {
            var result = await appointmentService.GetAvailableSlotsAsync(doctorId, date);
            return HandleResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await appointmentService.GetAllAsync();
            return Ok(appointments);
        }

        [Authorize(Roles = "Admin,Doctor,Patient")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await appointmentService.GetByIdAsync(id, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Patient,Doctor")]
        [HttpGet("my-appointments")]
        public async Task<IActionResult> GetMyAppointments()
        {
            var result = await appointmentService.GetMyAppointmentsAsync(User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Patient")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentDto dto)
        {
            var result = await appointmentService.CreateAsync(dto, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Doctor,Admin")]
        [HttpPatch("{id:int}/confirm")]
        public async Task<IActionResult> Confirm(int id)
        {
            var result = await appointmentService.ConfirmAsync(id, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Doctor,Admin")]
        [HttpPatch("{id:int}/complete")]
        public async Task<IActionResult> Complete(int id)
        {
            var result = await appointmentService.CompleteAsync(id, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Patient,Doctor,Admin")]
        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await appointmentService.CancelAsync(id, User);
            return HandleResult(result);
        }
    }
}
