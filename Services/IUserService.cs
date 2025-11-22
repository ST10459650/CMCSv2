using CMCSv2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMCSv2.Services
{
    public interface IUserService
    {

        Task<User?> ValidateLoginAsync(string username, string password);
        Task<bool> RegisterUserAsync(User user, string password);
        Task<User?> GetUserByIdAsync(int id);
        Task<IEnumerable<User>> GetAllUsersAsync();
    }
}

