using Application.Common.Results;
using Application.DTOs;
using MediatR;

namespace Application.Features.Commands.Login
{
    public record LoginCommand(string Username, string Password) : IRequest<Result<LoginDTO>>;
}
