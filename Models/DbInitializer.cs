using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediQueue.Models
{
    public static class DbInitializer
    {
        public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Doctor", "Patient" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        public static async Task SeedAdmin(UserManager<User> userManager)
        {
            var adminEmail = "admin@mediqueue.com";
            var user = await userManager.FindByEmailAsync(adminEmail);
            if (user == null)
            {
                var admin = new User
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "مدير النظام",
                    PhoneNumber = "01000000000"
                };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        public static async Task SeedDoctorsAndClinics(UserManager<User> userManager, MediQueueContext context)
        {
            // Skip if clinics already seeded
            if (await context.Clinics.AnyAsync()) return;

            // Seed Clinics
            var clinics = new List<Clinic>
            {
                new Clinic { Name = "عيادة النخيل الطبية",   Address = "القاهرة — مدينة نصر",   PhoneNumber = "0222345678" },
                new Clinic { Name = "مركز الوفاء الصحي",    Address = "الجيزة — المهندسين",     PhoneNumber = "0233456789" },
                new Clinic { Name = "مجمع الشفاء الطبي",    Address = "الإسكندرية — سيدي جابر", PhoneNumber = "0344567890" },
            };
            context.Clinics.AddRange(clinics);
            await context.SaveChangesAsync();

            // Seed Doctors
            var doctorData = new[]
            {
                new { Email="dr.khaled@mediqueue.com",  Name="د. خالد العتيبي",   Specialty="أمراض القلب",  ClinicIdx=0, Rating=4.9m, Price=300m, Slots="09:00,10:30,13:00,15:30", Image="https://images.unsplash.com/photo-1612349317150-e413f6a5b16d?w=400&h=400&fit=crop", About="استشاري أمراض قلب مع أكثر من 15 عاماً من الخبرة." },
                new { Email="dr.noura@mediqueue.com",   Name="د. نورة الشمري",    Specialty="الجلدية",       ClinicIdx=1, Rating=4.8m, Price=250m, Slots="09:30,11:00,14:00,16:00", Image="https://images.unsplash.com/photo-1594824476967-48c8b964273f?w=400&h=400&fit=crop", About="أخصائية جلدية تعنى بالأمراض الجلدية المزمنة والتجميل." },
                new { Email="dr.sara@mediqueue.com",    Name="د. سارة القحطاني",  Specialty="طب الأطفال",    ClinicIdx=0, Rating=4.7m, Price=200m, Slots="08:30,10:00,12:30,15:00", Image="https://images.unsplash.com/photo-1559839734-2b71ea197ec2?w=400&h=400&fit=crop", About="طبيبة أطفال تركز على النمو والتطور والتطعيمات." },
                new { Email="dr.faisal@mediqueue.com",  Name="د. فيصل الدوسري",  Specialty="المخ والأعصاب", ClinicIdx=2, Rating=4.9m, Price=350m, Slots="10:00,11:30,14:30,16:30", Image="https://images.unsplash.com/photo-1622253692010-333f2da6031d?w=400&h=400&fit=crop", About="استشاري أعصاب بخبرة في الصداع النصفي والصرع." },
                new { Email="dr.hend@mediqueue.com",    Name="د. هند المطيري",    Specialty="الباطنة",       ClinicIdx=1, Rating=4.6m, Price=220m, Slots="08:00,10:30,13:30,17:00", Image="https://images.unsplash.com/photo-1582750433449-648ed127bb54?w=400&h=400&fit=crop", About="طبيبة باطنية للكشف المبكر عن أمراض السكري والغدة الدرقية." },
            };

            foreach (var d in doctorData)
            {
                var existing = await userManager.FindByEmailAsync(d.Email);
                if (existing != null) continue;

                var doctor = new User
                {
                    UserName       = d.Email,
                    Email          = d.Email,
                    FullName       = d.Name,
                    PhoneNumber    = "010" + new Random().Next(10000000, 99999999),
                    Specialty      = d.Specialty,
                    ClinicID       = clinics[d.ClinicIdx].ClinicID,
                    Rating         = d.Rating,
                    PricePerSession = d.Price,
                    Currency       = "ج.م",
                    ProfileImageUrl = d.Image,
                    About          = d.About,
                    AvailableSlots = d.Slots,
                };

                var result = await userManager.CreateAsync(doctor, "Doctor@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(doctor, "Doctor");
            }

            // Seed one test patient
            var patientEmail = "patient@mediqueue.com";
            if (await userManager.FindByEmailAsync(patientEmail) == null)
            {
                var patient = new User
                {
                    UserName    = patientEmail,
                    Email       = patientEmail,
                    FullName    = "محمد المريض",
                    PhoneNumber = "01012345678",
                };
                var result = await userManager.CreateAsync(patient, "Patient@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(patient, "Patient");
            }
        }
    }
}
