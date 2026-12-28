using JobBoard.Api.DTOs;

namespace JobBoard.Api.Interfaces;

public interface IAuthenticationService
{
    Task<Account> RegisterAsync(RegisterInput input);
    Task<SessionToken> LoginAsync(LoginInput input);
    Task LogoutAsync(Account account, long version);
}
