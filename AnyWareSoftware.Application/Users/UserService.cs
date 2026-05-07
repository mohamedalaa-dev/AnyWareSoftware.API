using AnyWareSoftware.Application.Common;
using AnyWareSoftware.Application.Users.DTOs;
using AnyWareSoftware.Domain.Users;

namespace AnyWareSoftware.Application.Users
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;

        public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }

        public async Task<Result<UserResponse>> RegisterAsync(RegisterUserRequest request, CancellationToken ct = default)
        {
            var existing = await _userRepository.GetByEmailAsync(request.Email, ct);
            if (existing != null)
                return Result<UserResponse>.Failure("Email already registered.");

            var hash = _passwordHasher.Hash(request.Password);
            var user = User.Create(request.Name, request.Email, hash, UserRole.User);

            await _userRepository.AddAsync(user, ct);
            await _userRepository.SaveChangesAsync(ct);

            return Result<UserResponse>.Success(MapToResponse(user));
        }

        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, ct);
            if (user == null || user.IsDeleted)
                return Result<LoginResponse>.Failure("Invalid credentials.");

            if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
                return Result<LoginResponse>.Failure("Invalid credentials.");

            var token = _jwtService.GenerateToken(user);
            return Result<LoginResponse>.Success(new LoginResponse(token, user.Name, user.Email, user.Role.ToString()));
        }

        public async Task<Result<UserResponse>> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var user = await _userRepository.GetByIdAsync(id, ct);
            if (user == null || user.IsDeleted)
                return Result<UserResponse>.Failure("User not found.");

            return Result<UserResponse>.Success(MapToResponse(user));
        }

        public async Task<Result<IEnumerable<UserResponse>>> GetAllAsync(CancellationToken ct = default)
        {
            var users = await _userRepository.GetAllAsync(ct);
            var result = users.Where(u => !u.IsDeleted).Select(MapToResponse);
            return Result<IEnumerable<UserResponse>>.Success(result);
        }

        public async Task<Result<UserResponse>> CreateByAdminAsync(CreateUserByAdminRequest request, CancellationToken ct = default)
        {
            var existing = await _userRepository.GetByEmailAsync(request.Email, ct);
            if (existing != null)
                return Result<UserResponse>.Failure("Email already registered.");

            var role = Enum.TryParse<UserRole>(request.Role, true, out var parsedRole) ? parsedRole : UserRole.User;
            var hash = _passwordHasher.Hash(request.Password);
            var user = User.Create(request.Name, request.Email, hash, role);

            await _userRepository.AddAsync(user, ct);
            await _userRepository.SaveChangesAsync(ct);

            return Result<UserResponse>.Success(MapToResponse(user));
        }

        public async Task<Result> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var user = await _userRepository.GetByIdAsync(id, ct);
            if (user == null || user.IsDeleted)
                return Result.Failure("User not found.");

            user.SoftDelete();
            await _userRepository.SaveChangesAsync(ct);

            return Result.Success();
        }

        private static UserResponse MapToResponse(User user) =>
            new(user.Id, user.Name, user.Email, user.Role.ToString(), user.CreatedAt);
    }
}
