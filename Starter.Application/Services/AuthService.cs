using Starter.Application.Interfaces;
using Starter.Domain.Interfaces;
using Starter.Domain.Entities;

namespace Starter.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtService     = jwtService;
    }

    public async Task<string> RegisterAsync(string username, string password)
    {
        var existing = await _userRepository.GetByUsernameAsync(username);
        if (existing is not null)
            throw new ArgumentException("Username is already taken.");

        var hashedPassword = _passwordHasher.Hash(password);
        var user = User.Register(username, hashedPassword);
        await _userRepository.AddAsync(user);
        return _jwtService.GenerateToken(user.Id, user.Username, user.Role);
    }

    public async Task<string> LoginAsync(string username, string password)
    {
        var user = await _userRepository.GetByUsernameAsync(username);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        if (!_passwordHasher.Verify(password, user.HashedPassword))
            throw new ArgumentException("Your username or password are wrong.");

        return _jwtService.GenerateToken(user.Id, user.Username, user.Role);
    }
}
