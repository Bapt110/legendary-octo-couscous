using FluentValidation;
using MediatR;
using Tapoi.Application.Common;
using Tapoi.Application.Common.Exceptions;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.Users.Commands;

// --- Register ---
public record RegisterUserCommand(
    string Username, string Email, string Password,
    string FullName, int? Age, string? StudyField) : IRequest<AuthResultDto>;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
    }
}

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResultDto>
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;

    public RegisterUserCommandHandler(IUserRepository userRepo, ITokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    public async Task<AuthResultDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepo.GetByEmailAsync(request.Email) is not null)
            throw new ConflictException("A user with this email already exists.");

        if (await _userRepo.GetByUsernameAsync(request.Username) is not null)
            throw new ConflictException("A user with this username already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            Age = request.Age,
            StudyField = request.StudyField,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepo.AddAsync(user);

        return new AuthResultDto
        {
            Token = _tokenService.GenerateToken(user),
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email
        };
    }
}

// --- Login ---
public record LoginUserCommand(string Email, string Password) : IRequest<AuthResultDto>;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResultDto>
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;

    public LoginUserCommandHandler(IUserRepository userRepo, ITokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    public async Task<AuthResultDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByEmailAsync(request.Email)
            ?? throw new BadRequestException("Invalid email or password.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new BadRequestException("Invalid email or password.");

        return new AuthResultDto
        {
            Token = _tokenService.GenerateToken(user),
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email
        };
    }
}

// --- Update Profile ---
public record UpdateUserProfileCommand(
    Guid UserId, string? FullName, string? Bio,
    int? Age, string? StudyField, string? ProfilePictureUrl) : IRequest<Unit>;

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, Unit>
{
    private readonly IUserRepository _userRepo;

    public UpdateUserProfileCommandHandler(IUserRepository userRepo) => _userRepo = userRepo;

    public async Task<Unit> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByIdAsync(request.UserId)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        if (request.FullName is not null) user.FullName = request.FullName;
        if (request.Bio is not null) user.Bio = request.Bio;
        if (request.Age.HasValue) user.Age = request.Age;
        if (request.StudyField is not null) user.StudyField = request.StudyField;
        if (request.ProfilePictureUrl is not null) user.ProfilePictureUrl = request.ProfilePictureUrl;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepo.UpdateAsync(user);
        return Unit.Value;
    }
}

// --- Add Interest ---
public record AddUserInterestCommand(Guid UserId, string Label, string Icon) : IRequest<UserInterestDto>;

public class AddUserInterestCommandHandler : IRequestHandler<AddUserInterestCommand, UserInterestDto>
{
    private readonly IUserRepository _userRepo;

    public AddUserInterestCommandHandler(IUserRepository userRepo) => _userRepo = userRepo;

    public async Task<UserInterestDto> Handle(AddUserInterestCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByIdAsync(request.UserId)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        var interest = new UserInterest
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Label = request.Label,
            Icon = request.Icon
        };

        user.Interests.Add(interest);
        await _userRepo.UpdateAsync(user);

        return new UserInterestDto { Id = interest.Id, Label = interest.Label, Icon = interest.Icon };
    }
}

// --- Remove Interest ---
public record RemoveUserInterestCommand(Guid UserId, Guid InterestId) : IRequest<Unit>;

public class RemoveUserInterestCommandHandler : IRequestHandler<RemoveUserInterestCommand, Unit>
{
    private readonly IUserRepository _userRepo;

    public RemoveUserInterestCommandHandler(IUserRepository userRepo) => _userRepo = userRepo;

    public async Task<Unit> Handle(RemoveUserInterestCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByIdAsync(request.UserId)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        var interest = user.Interests.FirstOrDefault(i => i.Id == request.InterestId)
            ?? throw new NotFoundException(nameof(UserInterest), request.InterestId);

        user.Interests.Remove(interest);
        await _userRepo.UpdateAsync(user);
        return Unit.Value;
    }
}

