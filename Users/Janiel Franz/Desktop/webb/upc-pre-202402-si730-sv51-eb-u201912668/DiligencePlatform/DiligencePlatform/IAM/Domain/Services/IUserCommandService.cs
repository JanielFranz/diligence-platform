using DiligencePlatform.IAM.Domain.Model.Aggregates;
using DiligencePlatform.IAM.Domain.Model.Commands;

namespace DiligencePlatform.IAM.Domain.Services;

/// <summary>
/// User command service
/// </summary>
/// <remarks>
/// This service is responsible for handling user commands
/// </remarks>
public interface IUserCommandService
{
    /// <summary>
    /// Handle sign-in command 
    /// </summary>
    /// <param name="command">
    /// The <see cref="SignInCommand"/> sign-in command containing user information
    /// </param>
    /// <returns></returns>
    Task<(User user, string token)> Handle(SignInCommand command);
    
    Task Handle(SignUpCommand command);

    Task Handle(SeedUserCommand command);
}