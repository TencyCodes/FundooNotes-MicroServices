using MediatR;
using UserService.Application.DTOs;

namespace UserService.Application.Features.Users.Commands;

public record RegisterUserCommand(RegisterUserDto Dto):IRequest<Guid>;