using ServicesAbstraction.Contract;
using Shared.Dtos;

public class AuthService : IAuthService
{
    public async Task<bool> LoginAsync(LoginDto dto)
    {
        if (dto.Email == "admin@gmail.com" &&
            dto.Password == "123456")
        {
            return true;
        }

        return false;
    }
}