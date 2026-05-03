namespace MediQueue.Models
{
    public class Appointment
    {
        public int AppointmentID { get; set; }

        public string PatientID { get; set; }
        public User Patient { get; set; }

        public string DoctorID { get; set; }
        public User Doctor { get; set; }

        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;

        // Extra info from booking form
        public string? Reason { get; set; }
        public string? PatientName { get; set; }
        public string? PatientPhone { get; set; }

        public Queue Queue { get; set; }
    }
}
