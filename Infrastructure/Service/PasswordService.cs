using Domain.Entities;
using Domain.Interface.IService;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Service
{
    public class DummyUser { }
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<DummyUser> _passwordHasher = new PasswordHasher<DummyUser>();
        private readonly DummyUser _dummyUser = new(); // Dummy user instance for hashing context

        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(_dummyUser, password);
        }

        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(_dummyUser, hashedPassword, providedPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}
