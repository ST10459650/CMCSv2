using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMCSv2.Models
{
    public enum UserRole { Admin, Lecturer, ProgrammeCoordinator, AcademicManager }

    public class User
    {
        public int Id { get; set; }
        public int UserId { get; set; } 
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string Department { get; set; } = string.Empty;
        public DateTime DateSubmitted { get; set; } = DateTime.UtcNow;
        public ICollection<Claim> Claims { get; set; } = new List<Claim>();
    }
}

