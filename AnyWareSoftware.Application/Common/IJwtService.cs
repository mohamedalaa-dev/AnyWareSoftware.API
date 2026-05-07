using AnyWareSoftware.Domain.Users;

namespace AnyWareSoftware.Application.Common
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
