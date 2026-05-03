using MediQueue.BL;
using MediQueue.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MediQueue.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IQueueService _queueService;
        private readonly UserManager<User> _userManager;

        public DoctorController(
            IAppointmentService appointmentService,
            IQueueService queueService,
            UserManager<User> userManager)
        {
            _appointmentService = appointmentService;
            _queueService = queueService;
            _userManager = userManager;
        }

        // GET: /Doctor/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var doctor = await _userManager.GetUserAsync(User);
            var appointments = await _appointmentService.GetAppointmentsByDoctorAsync(doctor!.Id);
            
            var today = DateTime.Today;
            var todayAppointments = appointments.Where(a => a.AppointmentDate.Date == today).ToList();
            var upcomingCount = todayAppointments.Count(a => a.Status == AppointmentStatus.Confirmed || a.Status == AppointmentStatus.Booked);
            var completedCount = todayAppointments.Count(a => a.Status == AppointmentStatus.Completed);
            
            ViewData["TotalToday"] = todayAppointments.Count;
            ViewData["Upcoming"] = upcomingCount;
            ViewData["Completed"] = completedCount;

            return View(todayAppointments.OrderBy(a => a.AppointmentTime).ToList());
        }

        // GET: /Doctor/Queue
        public async Task<IActionResult> Queue()
        {
            var doctor = await _userManager.GetUserAsync(User);
            var activeQueues = await _queueService.GetActiveQueuesAsync(doctor!.Id);
            return View(activeQueues.OrderBy(q => q.Position).ToList());
        }

        // POST: /Doctor/CallNext
        [HttpPost]
        public async Task<IActionResult> CallNext()
        {
            var doctor = await _userManager.GetUserAsync(User);
            var activeQueues = await _queueService.GetActiveQueuesAsync(doctor!.Id);
            
            var currentPatient = activeQueues.OrderBy(q => q.Position).FirstOrDefault();
            if (currentPatient != null)
            {
                // Mark appointment as completed
                var appointment = currentPatient.Appointment;
                appointment.Status = AppointmentStatus.Completed;
                await _appointmentService.UpdateAppointmentAsync(appointment);

                // Reorder the rest of the queue
                await _queueService.ReorderQueueAsync(doctor.Id);
            }

            return RedirectToAction(nameof(Queue));
        }
    }
}
