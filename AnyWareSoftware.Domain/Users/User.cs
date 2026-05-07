using AnyWareSoftware.Domain.Common;

namespace AnyWareSoftware.Domain.Users
{
    public class User : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public UserRole Role { get; private set; }
        public bool IsDeleted { get; private set; }

        private User() { } // EF Core

        public static User Create(string name, string email, string passwordHash, UserRole role = UserRole.User)
        {
            return new User
            {
                Name = name,
                Email = email,
                PasswordHash = passwordHash,
                Role = role,
                IsDeleted = false
            };
        }

        public void SoftDelete() => IsDeleted = true;

    }

    public enum UserRole
    {
        User,
        Admin
    }
}
