using System.ComponentModel.DataAnnotations;
using MediQueue.Models;

namespace MediQueue.ViewModel
{
    public class AppointmentVM
    {
        public int AppointmentID { get; set; }

        public string PatientID { get; set; }

        [Required(ErrorMessage = "اسم المريض مطلوب")]
        public string PatientName { get; set; }

        [Required(ErrorMessage = "رقم الجوال مطلوب")]
        public string PatientPhone { get; set; }

        [Required(ErrorMessage = "الطبيب مطلوب")]
        public string DoctorID { get; set; }

        public string? DoctorName { get; set; }

        public string? Reason { get; set; }

        [Required(ErrorMessage = "تاريخ الموعد مطلوب")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "وقت الموعد مطلوب")]
        [DataType(DataType.Time)]
        public TimeSpan AppointmentTime { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;
    }
}

