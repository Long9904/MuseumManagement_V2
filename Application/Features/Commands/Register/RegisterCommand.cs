using Application.Common.Results;
using Application.DTOs;
using MediatR;

namespace Application.Features.Commands.Register
{
    public record RegisterCommand (string Username, string Password, string Email) : IRequest<Result<RegisterDTO>>;
}
