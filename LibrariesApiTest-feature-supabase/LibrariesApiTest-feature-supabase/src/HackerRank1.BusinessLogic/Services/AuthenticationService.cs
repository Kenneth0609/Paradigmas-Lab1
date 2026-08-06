using HackerRank1.Entities.DTO;

namespace HackerRank1.BusinessLogic.Services;

public interface IAuthenticationService
{
    Task<ServiceResult<User>> AuthenticateAsync(string email, string password);
}

public class AuthenticationService : IAuthenticationService
{
    public Task<ServiceResult<User>> AuthenticateAsync(string email, string password)
    {
        if (email == "admin" && password == "1234")
        {
            var user = new User() { Id = 1, Email = email, Password = password, Role = "admin" };
            return Task.FromResult(ServiceResult<User>.Success(user));
        }

        return Task.FromResult(ServiceResult<User>.Unauthorized("Invalid credentials."));
    }
}
