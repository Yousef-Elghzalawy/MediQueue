using Microsoft.AspNetCore.Identity;

namespace MediQueue.Models
{
    public class User: IdentityUser
    {
        public string FullName { get; set; }

        public string PhoneNumber { get; set; }

        // Doctor-specific fields
        public string? Specialty { get; set; }
        public int? ClinicID { get; set; }
        public Clinic? Clinic { get; set; }

        public string? ProfileImageUrl { get; set; }
        public decimal? Rating { get; set; }
        public decimal? PricePerSession { get; set; }
        public string? Currency { get; set; } = "ج.م";
        public string? About { get; set; }

        // Available time slots stored as comma-separated string e.g. "09:00,10:30,13:00"
        public string? AvailableSlots { get; set; }

        public ICollection<Appointment> PatientAppointments { get; set; }
        public ICollection<Appointment> DoctorAppointments { get; set; }
    }
}
