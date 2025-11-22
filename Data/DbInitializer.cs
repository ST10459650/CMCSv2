using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMCSv2.Models;
using Microsoft.EntityFrameworkCore;

namespace CMCSv2.Data
{
    public static class DbInitializer
    {
        public static void Initialize(CMCSContext context)
        {
            try
            {
                // Ensure the database is created and migrations are applied
                context.Database.Migrate();

                // --- Seed Users safely ---
                if (!context.Users.Any(u => u.FullName == "System Administrator"))
                {
                    var admin = new User
                    {
                        FullName = "System Administrator",
                        PasswordHash = "aDMIN185", // Replace with a hash later!
                        Role = UserRole.Admin,
                        DateSubmitted = DateTime.UtcNow
                    };
                    context.Users.Add(admin);
                }

                if (!context.Users.Any(u => u.FullName == "Dr. Alice Smith"))
                {
                    var lecturer = new User
                    {
                        FullName = "Dr. Alice Smith",
                        PasswordHash = "passF4",
                        Role = UserRole.Lecturer,
                        DateSubmitted = DateTime.UtcNow
                    };
                    context.Users.Add(lecturer);
                }

                context.SaveChanges();

                // --- Seed Claims ---
                if (!context.Claims.Any())
                {
                    var lecturer = context.Users.FirstOrDefault(u => u.Role == UserRole.Lecturer);

                    if (lecturer != null)
                    {
                        var claim = new Claim
                        {
                            LecturerId = lecturer.Id,
                            Title = "Conference Attendance Claim",
                            Description = "Reimbursement for academic conference participation.",
                            Status = ClaimStatus.Pending,
                            DateSubmitted = DateTime.UtcNow
                        };

                        context.Claims.Add(claim);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error during database initialization: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"🔍 Inner exception: {ex.InnerException.Message}");
                }

                // You might also log to a file instead:
                // File.AppendAllText("db_init_log.txt", $"{DateTime.Now}: {ex}\n");
            }
        }
    }
}




