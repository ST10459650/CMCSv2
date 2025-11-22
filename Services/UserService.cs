using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using CMCSv2.Data;
using CMCSv2.Models;

namespace CMCSv2.Services
{  
        public class UserService : IUserService
        {
            private readonly CMCSContext _context;

            public UserService(CMCSContext context)
            {
                _context = context;
            }

            public async Task<User?> ValidateLoginAsync(string username, string password)
            {
                var hashed = HashPassword(password);
                return await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == hashed);
            }

            public async Task<bool> RegisterUserAsync(User user, string password)
            {
                if (await _context.Users.AnyAsync(u => u.Username == user.Username))
                    return false;

                user.PasswordHash = HashPassword(password);
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return true;
            }

            public async Task<User?> GetUserByIdAsync(int id)
            {
                return await _context.Users.FindAsync(id);
            }

            public async Task<IEnumerable<User>> GetAllUsersAsync()
            {
                return await _context.Users.ToListAsync();
            }

            private static string HashPassword(string password)
            {
                using var sha = SHA256.Create();
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }

