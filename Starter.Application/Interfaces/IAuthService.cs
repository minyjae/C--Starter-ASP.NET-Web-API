namespace Starter.Application.Interfaces;

public interface IAuthService
{
    Task<string> RegisterAsync(string username, string password); // returns JWT token
    Task<string> LoginAsync(string username, string password);    // returns JWT token
}
