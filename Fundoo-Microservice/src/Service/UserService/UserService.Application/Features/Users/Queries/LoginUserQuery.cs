using MediatR;
using UserService.Application.DTOs;

namespace UserService.Application.Features.Users.Queries;

public record LoginUserQuery(LoginDto Dto): IRequest<AuthResponseDto>;