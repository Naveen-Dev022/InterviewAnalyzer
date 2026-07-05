using FluentValidation;
using InterviewAnalyzer.Application.DTO;
using InterviewAnalyzer.Application.Interfaces.Persistence;
using InterviewAnalyzer.Application.Interfaces.Services;
using InterviewAnalyzer.Domain.Entities;
using InterviewAnalyzer.Domain.Exceptions;

namespace InterviewAnalyzer.Application.Services;

public class UserService:IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IValidator<RegisterUserRequest> _validator;

    public UserService(IUserRepository userRepository, IValidator<RegisterUserRequest> validator)
    {
        _userRepository = userRepository;
        _validator = validator;
    }

    public async Task<UserResponse> RegisterUser(RegisterUserRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            throw new BusinessException(
                string.Join(", ",
                    validationResult.Errors.Select(x => x.ErrorMessage)));
        }

        var existingUser = await _userRepository.GetByEmailAsync(request.Email);

        if (existingUser != null)
        {
            throw new BusinessException("User already exists");
        }

        var user = new User(request.Email);

        await _userRepository.AddAsync(user);
        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email
        };
    }
    public async Task<List<UserResponse>> GetAllUsers()
    {
        var users = await _userRepository.GetAllAsync();

        return [.. users.Select(user => new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            IsVerified = user.IsVerified
        })];
    }
}