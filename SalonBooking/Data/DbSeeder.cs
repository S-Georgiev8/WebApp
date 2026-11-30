using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalonBooking.Models;
namespace SalonBooking.Data
{
    public class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var db = services.GetRequiredService<ApplicationDbContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // Роли
            foreach (var role in new[] { "Admin", "Client" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Потребители
            var admin = await EnsureUserAsync(userManager, "admin@salon.bg", "Администратор", "Admin123!", "Admin");
            var client1 = await EnsureUserAsync(userManager, "client@salon.bg", "Мария Клиентова", "Client123!", "Client");
            var client2 = await EnsureUserAsync(userManager, "client2@salon.bg", "Петър Петров", "Client123!", "Client");

            // Останалото само ако базата е празна
            if (await db.Services.AnyAsync()) return;

            // Услуги
            var s1 = new Service { Name = "Дамско подстригване", Description = "Измиване, подстригване и оформяне.", Price = 40m, DurationMinutes = 45 };
            var s2 = new Service { Name = "Мъжко подстригване", Description = "Класическо или модерно подстригване.", Price = 20m, DurationMinutes = 30 };
            var s3 = new Service { Name = "Боядисване", Description = "Боядисване на цялата коса.", Price = 90m, DurationMinutes = 120 };
            var s4 = new Service { Name = "Маникюр", Description = "Оформяне и лакиране на ноктите на ръцете.", Price = 30m, DurationMinutes = 60 };
            var s5 = new Service { Name = "Педикюр", Description = "Грижа и лакиране на ноктите на краката.", Price = 40m, DurationMinutes = 60 };
            var s6 = new Service { Name = "Професионален грим", Description = "Дневен или вечерен грим.", Price = 50m, DurationMinutes = 45 };
            var s7 = new Service { Name = "Почистване на лице", Description = "Дълбоко почистване и хидратираща маска.", Price = 45m, DurationMinutes = 60 };
            db.Services.AddRange(s1, s2, s3, s4, s5, s6, s7);

            // Служители
            var e1 = new Employee { FullName = "Мария Иванова" };
            var e2 = new Employee { FullName = "Елена Петрова" };
            var e3 = new Employee { FullName = "Ива Георгиева" };
            var e4 = new Employee { FullName = "Николай Димитров" };
            var e5 = new Employee { FullName = "Десислава Колева", IsActive = false };
            db.Employees.AddRange(e1, e2, e3, e4, e5);

            await db.SaveChangesAsync();   // за да получат Id

            // Кой какво извършва
            void Link(Employee e, params Service[] list)
            {
                foreach (var s in list)
                    db.EmployeeServices.Add(new EmployeeService { EmployeeId = e.Id, ServiceId = s.Id });
            }
            Link(e1, s1, s3);
            Link(e2, s4, s5);
            Link(e3, s1, s6, s7);
            Link(e4, s2, s3);
            Link(e5, s4);

            // Часове спрямо днешната дата
            Appointment Make(ApplicationUser c, Service s, Employee e, int day, int hour, AppointmentStatus status)
            {
                var start = DateTime.Today.AddDays(day).AddHours(hour);
                return new Appointment
                {
                    ClientId = c.Id,
                    ServiceId = s.Id,
                    EmployeeId = e.Id,
                    StartTime = start,
                    EndTime = start.AddMinutes(s.DurationMinutes),
                    Status = status,
                    TotalPrice = s.Price,
                    SpecialNotes = string.Empty
                };
            }

            db.Appointments.AddRange(
                // минали
                Make(client1, s1, e1, -21, 10, AppointmentStatus.Confirmed),
                Make(client1, s4, e2, -14, 14, AppointmentStatus.Confirmed),
                Make(client2, s3, e4, -10, 11, AppointmentStatus.Confirmed),
                Make(client2, s2, e4, -7, 9, AppointmentStatus.Confirmed),
                Make(client1, s6, e3, -5, 15, AppointmentStatus.Cancelled),
                Make(client1, s5, e2, -3, 10, AppointmentStatus.Confirmed),
                Make(client2, s1, e3, -2, 12, AppointmentStatus.Confirmed),
                // предстоящи
                Make(client1, s1, e1, 1, 10, AppointmentStatus.Confirmed),
                Make(client2, s2, e4, 1, 13, AppointmentStatus.Pending),
                Make(client1, s4, e2, 2, 11, AppointmentStatus.Pending),
                Make(client2, s6, e3, 3, 14, AppointmentStatus.Confirmed),
                Make(client1, s3, e1, 4, 10, AppointmentStatus.Pending),
                Make(client2, s5, e2, 5, 16, AppointmentStatus.Cancelled),
                Make(client1, s2, e4, 6, 9, AppointmentStatus.Confirmed)
            );

            await db.SaveChangesAsync();
        }

        private static async Task<ApplicationUser> EnsureUserAsync(
            UserManager<ApplicationUser> userManager, string email, string fullName, string password, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user != null) return user;

            user = new ApplicationUser { UserName = email, Email = email, FullName = fullName, EmailConfirmed = true };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

            await userManager.AddToRoleAsync(user, role);
            return user;
        }
    }
}

