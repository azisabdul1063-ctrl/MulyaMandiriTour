using MulyaMandiriTour.Data;
using MulyaMandiriTour.Models.Entities;

namespace MulyaMandiriTour.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public User? ValidateUser(string username, string password)
        {
            // SIMPLE LOGIN (UAS VERSION)
            // nanti bisa upgrade hash password

            return _context.Users
                .FirstOrDefault(x => x.Username == username && x.PasswordHash == password);
        }
    }
}