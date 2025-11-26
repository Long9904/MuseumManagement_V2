using Application.Common.Exceptions;
using Application.Common.Results;
using Application.DTOs;
using Domain;
using Domain.Entities;
using Domain.Enums;
using Domain.Interface.IRepository;
using Domain.Interface.IService;
using MediatR;

namespace Application.Features.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterDTO>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IPasswordService _passwordService;
        public RegisterCommandHandler(IUnitOfWork unitOfWork, IPasswordService passwordService)
        {
            _unitOfWork = unitOfWork;
            _passwordService = passwordService;
        }
        public async Task<Result<RegisterDTO>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            // Check if the username or email already exists
            if (await _unitOfWork.UserRepository.ExistsAsync(u => u.Email == request.Email))
                throw new DuplicateException("Email already exists.");

            if (await _unitOfWork.UserRepository.ExistsAsync(u => u.Username == request.Username))
                throw new DuplicateException("Username already exists.");

            var hashedPassword = _passwordService.HashPassword(request.Password);

            User newUser = new User
            {
                Id = IdGenerator.GenerateUserId(),
                Username = request.Username,
                Password = hashedPassword,
                Email = request.Email,
                Role = UserRole.Member,
                Status = UserStatus.Inactive,
                CreatedAt = DateTime.UtcNow
            };

            UserSettings newUserSettings = new UserSettings
            {
                Id = IdGenerator.GenerateUserSettingsId(),
                User = newUser,
                Language = "en-US",
                TimeZone = "UTC+7",
                ReceiveNotifications = true,
                DarkMode = false,
                CreatedAt = DateTime.UtcNow
            };

            await using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                await _unitOfWork.UserRepository.AddAsync(newUser);
                await _unitOfWork.UserSettingsRepository.AddAsync(newUserSettings);
                await _unitOfWork.SaveChangeAsync();
                await transaction.CommitAsync();
            } catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }

            // Map
            RegisterDTO registerDTO = new RegisterDTO
            {
                Username = newUser.Username,
                Email = newUser.Email,
            };

            return Result<RegisterDTO>.Success(registerDTO, 200);
        }
    }
}
