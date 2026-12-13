using TaskManagerApi.DTOs.Requests;
using TaskManagerApi.DTOs.Responses;
using TaskManagerApi.Entities;
using TaskManagerApi.Entities.Enums;
using TaskManagerApi.Repositories;

namespace TaskManagerApi.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<ServiceResult<UserResponse>> RegisterAsync(RegisterRequest request)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(email))
            return ServiceResult<UserResponse>.Fail(ResultStatus.BadRequest, "Email is already registered.");

        if (await _userRepository.UsernameExistsAsync(username))
            return ServiceResult<UserResponse>.Fail(ResultStatus.BadRequest, "Username is already taken.");

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.User // always User; the client cannot choose a role
        };

        await _userRepository.AddAsync(user);

        return ServiceResult<UserResponse>.Ok(new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role.ToString()
        });
    }

    public async Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(email);

        // Same message for both cases so we don't reveal which emails exist
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return ServiceResult<AuthResponse>.Fail(ResultStatus.Unauthorized, "Invalid email or password.");

        var (token, expiresAt) = _tokenService.CreateToken(user);

        return ServiceResult<AuthResponse>.Ok(new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            Username = user.Username,
            Role = user.Role.ToString()
        });
    }
}