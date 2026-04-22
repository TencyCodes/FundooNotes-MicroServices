using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using UserService.Application.DTOs;
using UserService.Application.Features.Users.Queries;
using UserService.Application.Interfaces;

namespace UserService.Application.Features.Users.Handlers;

public class LoginUserQueryHandler
    : IRequestHandler<LoginUserQuery, AuthResponseDto>
{
    private readonly IUserRepository _repo;
    private readonly IJwtTokenService _jwtService;

    public LoginUserQueryHandler(
        IUserRepository repo,
        IJwtTokenService jwtService)
    {
        _repo = repo;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> Handle(LoginUserQuery request, CancellationToken ct)
    {
        var user = await _repo.GetByEmailAsync(request.Dto.Email)
            ?? throw new Exception("Invalid credentials");

        var isValid = BCrypt.Net.BCrypt.Verify(
            request.Dto.Password,
            user.PasswordHash
        );

        if (!isValid)
            throw new Exception("Invalid credentials");

        var token = _jwtService.GenerateToken(user);

        return new AuthResponseDto(
            token,
            user.Email,
            $"{user.FirstName} {user.LastName}".Trim()
        );
    }
}