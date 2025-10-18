using System.Net.Mime;

using DiligencePlatform.IAM.Domain.Services;
using DiligencePlatform.IAM.Infrastructure.Pipeline.Middleware.Attributes;
using DiligencePlatform.IAM.Interfaces.REST.Resources;
using DiligencePlatform.IAM.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace DiligencePlatform.IAM.Interfaces.REST;

/// <summary>
/// Represents the authentication controller. 
/// </summary>
/// <param name="userCommandService">
/// The <see cref="IUserCommandService"/> service.
/// </param>
[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Authentication Endpoints")]
public class AuthenticationController(IUserCommandService userCommandService) : ControllerBase
{
    /// <summary>
    /// Signs in the user. 
    /// </summary>
    /// <param name="resource">
    /// The <see cref="SignInResource"/> resource.
    /// </param>
    /// <returns>
    /// The <see cref="AuthenticatedUserResource"/> resource.
    /// </returns>
    [AllowAnonymous]
    [HttpPost("sign-in")]
    [SwaggerOperation(
        Summary = "Signs in the user.",
        Description = "Signs in the user.",
        OperationId = "SignIn")]
    [SwaggerResponse(StatusCodes.Status200OK, "The user was authenticated.", typeof(AuthenticatedUserResource))]
    public async Task<IActionResult> SignIn([FromBody] SignInResource resource)
    {
        var signInCommand = SignInCommandFromResourceAssembler.ToCommandFromResource(resource);
        var authenticatedUser = await userCommandService.Handle(signInCommand);
        var authenticatedUserResource =
            AuthenticatedUserResourceFromEntityAssembler.ToResourceFromEntity(authenticatedUser.user,
                authenticatedUser.token);
        return Ok(authenticatedUserResource);
    }
    
}