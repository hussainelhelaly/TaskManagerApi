using TaskManagerApi.Entities;

namespace TaskManagerApi.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}