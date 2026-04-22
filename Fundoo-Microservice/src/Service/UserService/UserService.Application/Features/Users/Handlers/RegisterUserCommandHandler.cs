using MediatR;
using UserService.Application.Features.Users.Commands;
using UserService.Application.Interfaces;
using UserService.Domain.Entities;

namespace UserService.Application.Features.Users.Handlers;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
{
    private readonly IUserRepository _repo;
    public RegisterUserCommandHandler(IUserRepository repo)
    {
        _repo = repo;
    }
    public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken ct)
    {
        var existingUser = await _repo.GetByEmailAsync(request.Dto.Email);

        if (existingUser != null) { throw new Exception("User already exists"); }
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Dto.Password);

        var user = new User(
            request.Dto.FirstName,
            request.Dto.LastName,
            request.Dto.Email,
            hashedPassword);
        await _repo.CreateAsync(user);

        return user.Id;
    }
}