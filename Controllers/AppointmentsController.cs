using MediQueue.BL;
using MediQueue.Models;
using MediQueue.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MediQueue.Controllers
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IUserService _userService;
        private readonly IQueueService _queueService;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(
            IAppointmentService appointmentService,
            IUserService userService,
            IQueueService queueService,
            UserManager<User> userManager,
            ILogger<AppointmentsController> logger)
        {
            _appointmentService = appointmentService;
            _userService = userService;
            _queueService = queueService;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: /Appointments/MyAppointments
        public async Task<IActionResult> MyAppointments()
        {
            var user = await _userManager.GetUserAsync(User);
            var appointments = await _appointmentService.GetAppointmentsByPatientAsync(user!.Id);
            return View(appointments);
        }

        // GET: /Appointments/Book?doctorId=X
        [HttpGet]
        public async Task<IActionResult> Book(string doctorId, string? time = null)
        {
            var doctor = await _userService.GetUserByIdAsync(doctorId);
            if (doctor == null || !await _userManager.IsInRoleAsync(doctor, "Doctor"))
                return NotFound("الطبيب غير موجود");

            var user = await _userManager.GetUserAsync(User);
            
            ViewData["Doctor"] = doctor;
            ViewData["SelectedTime"] = time;

            var model = new AppointmentVM
            {
                DoctorID = doctor.Id,
                DoctorName = doctor.FullName,
                PatientID = user!.Id,
                PatientName = user.FullName,
                PatientPhone = user.PhoneNumber,
                AppointmentDate = DateTime.Today,
                AppointmentTime = time != null ? TimeSpan.Parse(time) : TimeSpan.Zero
            };

            return View(model);
        }

        // POST: /Appointments/Book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(AppointmentVM model)
        {
            var doctor = await _userService.GetUserByIdAsync(model.DoctorID);
            ViewData["Doctor"] = doctor;

            if (!ModelState.IsValid)
                return View(model);

            var appointment = new Appointment
            {
                PatientID = model.PatientID,
                DoctorID = model.DoctorID,
                AppointmentDate = model.AppointmentDate,
                AppointmentTime = model.AppointmentTime,
                PatientName = model.PatientName,
                PatientPhone = model.PatientPhone,
                Reason = model.Reason,
                Status = AppointmentStatus.Confirmed
            };

            var created = await _appointmentService.CreateAppointmentAsync(appointment);

            var queue = new Queue
            {
                AppointmentID = created.AppointmentID,
                DoctorID = model.DoctorID,
                Position = await _queueService.GetNextPositionAsync(model.DoctorID),
                EstimatedTime = model.AppointmentDate.Add(model.AppointmentTime),
                IsActive = true
            };

            await _queueService.CreateQueueAsync(queue);

            return RedirectToAction(nameof(Track), new { id = created.AppointmentID });
        }

        // GET: /Appointments/Track/5
        public async Task<IActionResult> Track(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null) return NotFound();

            // Ensure patient can only track their own appointment
            var user = await _userManager.GetUserAsync(User);
            if (appointment.PatientID != user!.Id && !User.IsInRole("Admin"))
                return Forbid();

            return View(appointment);
        }

        // API Endpoint for frontend polling
        [HttpGet]
        public async Task<IActionResult> GetQueueStatus(int id)
        {
            var queue = await _queueService.GetQueueByAppointmentAsync(id);
            if (queue == null) return NotFound();

            var peopleAhead = queue.Position - 1;
            
            return Json(new {
                position = queue.Position,
                peopleAhead = peopleAhead < 0 ? 0 : peopleAhead,
                estimatedTime = queue.EstimatedTime.ToString("hh:mm tt"),
                isActive = queue.IsActive
            });
        }

        // POST: /Appointments/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            await _appointmentService.CancelAppointmentAsync(id);
            return RedirectToAction(nameof(MyAppointments));
        }
    }
}
