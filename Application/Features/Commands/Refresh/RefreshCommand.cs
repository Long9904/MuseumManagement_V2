using Application.Common.Results;
using Application.DTOs;
using MediatR;

namespace Application.Features.Commands.Refresh
{
    public record RefreshCommand(string RefreshToken) : IRequest<Result<LoginDTO>>;
}
