using Application.Common.Options;
using Application.Features.Commands.Login;
using Application.Features.Commands.Logout;
using Application.Features.Commands.Refresh;
using Application.Features.Commands.Register;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ToDoApp.Controllers
{
    [Route("api/v1/authentication")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly JwtSettings _jwt;

        public AuthenticationController(IMediator mediator, IOptions<JwtSettings> jwtOptions)
        {
            _mediator = mediator;
            _jwt = jwtOptions.Value;
        }


        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }


        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var result = await _mediator.Send(command);
            var refreshToken = result?.Value?.RefreshToken;
            var accessToken = result?.Value?.AccessToken;
            if (refreshToken == null || accessToken == null)
            {
                throw new UnauthorizedAccessException("Token is invalid");
            }

            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(_jwt.RefreshExpireDays)
            });

            return Ok(result);
        }


        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized("Session expired. Please login again.");
            }

            var result = await _mediator.Send(new RefreshCommand(refreshToken));
            if (!result.IsSuccess)
            {
                return Unauthorized(result.Errors);
            }

            var newRefreshToken = result?.Value?.RefreshToken;
            var newAccessToken = result?.Value?.AccessToken;
            if (newRefreshToken == null || newAccessToken == null)
            {
                throw new UnauthorizedAccessException("Token is invalid");
            }

            Response.Cookies.Append("refreshToken", newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(_jwt.RefreshExpireDays)
            });

            return Ok(result);
        }


        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized("Session expired. Please login again.");
            }
            var result = await _mediator.Send(new LogoutCommand(refreshToken));
            if (!result.IsSuccess)
            {
                return Unauthorized(result.Errors);
            }
            Response.Cookies.Delete("refreshToken");
            return Ok("Logged out successfully");
        }

        [HttpGet("test-admin-check")]
        [Authorize (Roles = "Admin")]
        public IActionResult TestAdminCheck()
        {
            return Ok("You are an Admin!");
        }

        [HttpGet("test-role-check")]
        public IActionResult TestMemberCheck()
        {
            var roles = User.Claims.Select(c => c.Type == "role" ? c.Value : null).ToList();
            var allClaims = User.Claims.Select(c => $"{c.Type}: {c.Value}").ToList();
            return Ok(new { roles, allClaims });
        }

        [HttpGet("test-member-check")]
        [Authorize(Roles = "Member,Admin")]
        public IActionResult TestMemberCheck2()
        {
            return Ok("You are a Member or Admin!");
        }

    }
}
