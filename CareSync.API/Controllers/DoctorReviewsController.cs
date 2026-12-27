using CareSync.Application.DTOs.DoctorReview;
using CareSync.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareSync.API.Controllers
{
    public class DoctorReviewsController : BaseController
    {
        private readonly IDoctorReviewService doctorReviewService;

        public DoctorReviewsController(IDoctorReviewService doctorReviewService)
        {
            this.doctorReviewService = doctorReviewService;
        }

        [AllowAnonymous]
        [HttpGet("doctor/{doctorId:int}")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var result = await doctorReviewService.GetByDoctorIdAsync(doctorId);
            return HandleResult(result);
        }

        [Authorize(Roles = "Patient")]
        [HttpGet("my-reviews")]
        public async Task<IActionResult> GetMyReviews()
        {
            var result = await doctorReviewService.GetMyReviewsAsync(User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Patient")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateDoctorReviewDto dto)
        {
            var result = await doctorReviewService.CreateAsync(dto, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Patient")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CreateOrUpdateDoctorReviewDto dto)
        {
            var result = await doctorReviewService.UpdateAsync(id, dto, User);
            return HandleResult(result);
        }

        [Authorize(Roles = "Patient,Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await doctorReviewService.DeleteAsync(id, User);
            return HandleResult(result);
        }
    }
}
