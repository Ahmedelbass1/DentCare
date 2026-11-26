using DentCare.Models;
using DentCare.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DentCare.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext context = new AppDbContext();

        public IActionResult Index()
        {
            var doctors = context.Doctors.AsQueryable();

            return View(doctors);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }

    public class AppointmentController : Controller
    {
        private readonly AppDbContext context = new AppDbContext();

      
        public async Task<IActionResult> Available(int doctorId)
        {
            var doctor = await context.Doctors
                .FirstOrDefaultAsync(d => d.Id == doctorId);

            if (doctor == null)
            {
                return NotFound();
            }

            var appointments = await context.DoctorAppointments
                .Where(a => a.DoctorId == doctorId
                         && !a.IsBooked
                         && a.StartTime > DateTime.Now)
                .OrderBy(a => a.StartTime)
                .ToListAsync();

            var model = new AvailableAppointmentsViewModel
            {
                Doctor = doctor,
                Appointments = appointments
            };

            return View(model);
        }


        
        [HttpGet]
        public async Task<IActionResult> Register(int appointmentId)
        {
            var appointment = await context.DoctorAppointments
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null ||
                appointment.IsBooked ||
                appointment.StartTime <= DateTime.Now)
            {
                return NotFound();
            }

            return View(appointment);
        }


   
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            int appointmentId,
            string FullName,
            string NationalId,
            string PhoneNumber)
        {
       
            if (string.IsNullOrWhiteSpace(FullName) ||
                string.IsNullOrWhiteSpace(NationalId) ||
                string.IsNullOrWhiteSpace(PhoneNumber))
            {
                ModelState.AddModelError("", "Please complete all fields.");

                return await ReturnRegisterView(appointmentId);
            }

            FullName = FullName.Trim();
            NationalId = NationalId.Trim();
            PhoneNumber = PhoneNumber.Trim();

           
            if (NationalId.Length != 14 ||
                !NationalId.All(c => c >= '0' && c <= '9'))
            {
                ModelState.AddModelError(
                    "NationalId",
                    "National ID must contain 14 digits.");

                return await ReturnRegisterView(appointmentId);
            }

           
            if (PhoneNumber.Length != 11 ||
                !PhoneNumber.All(c => c >= '0' && c <= '9'))
            {
                ModelState.AddModelError(
                    "PhoneNumber",
                    "Phone Number must contain 11 digits.");

                return await ReturnRegisterView(appointmentId);
            }


           
            var appointment = await context.DoctorAppointments
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
            {
                return NotFound();
            }

            if (appointment.IsBooked ||
                appointment.StartTime <= DateTime.Now)
            {
                TempData["ErrorMessage"] =
                    "Sorry, this appointment is no longer available.";

                return RedirectToAction(
                    "Available",
                    new { doctorId = appointment.DoctorId });
            }


            
            await using var transaction =
                await context.Database.BeginTransactionAsync();

            try
            {
             
                var user = await context.Users
                    .FirstOrDefaultAsync(u => u.NationalId == NationalId);


             
                if (user == null)
                {
                    user = new User
                    {
                        FullName = FullName,
                        NationalId = NationalId,
                        PhoneNumber = PhoneNumber
                    };

                    context.Users.Add(user);

                    await context.SaveChangesAsync();
                }
                else
                {
                    
                    user.FullName = FullName;
                    user.PhoneNumber = PhoneNumber;

                    await context.SaveChangesAsync();
                }


           
                appointment.UserId = user.Id;
                appointment.IsBooked = true;
                appointment.BookedAt = DateTime.Now;

                await context.SaveChangesAsync();


                await transaction.CommitAsync();


               
                TempData["SuccessMessage"] =
                    "Appointment Booked Successfully!";


                return RedirectToAction(
                    "Available",
                    new { doctorId = appointment.DoctorId });
            }

            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();

                TempData["ErrorMessage"] =
                    "Sorry, this appointment has already been booked.";

                return RedirectToAction(
                    "Available",
                    new { doctorId = appointment.DoctorId });
            }

            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                TempData["ErrorMessage"] =
                    "Unable to complete your booking. Please try again.";

                return RedirectToAction(
                    "Available",
                    new { doctorId = appointment.DoctorId });
            }
        }


        private async Task<IActionResult> ReturnRegisterView(int appointmentId)
        {
            var appointment = await context.DoctorAppointments
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null ||
                appointment.IsBooked ||
                appointment.StartTime <= DateTime.Now)
            {
                return NotFound();
            }

            return View("Register", appointment);
        }
    }
}