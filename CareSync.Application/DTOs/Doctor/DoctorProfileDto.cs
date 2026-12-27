namespace CareSync.Application.DTOs.Doctor
{
    public class DoctorProfileDto : DoctorDto
    {
        public string FullNameAr { get; set; } = string.Empty;
        public string BioAr { get; set; } = string.Empty;
        public string BioEn { get; set; } = string.Empty;
    }
}
