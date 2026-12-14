using Microsoft.AspNetCore.Mvc;
using RecipeBook.Application.UseCases.User.Register;
using RecipeBook.Communication.Requests;

namespace RecipeBook.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public sealed class UsersController : ControllerBase
{
    private readonly IRegisterUserAccountUseCase _registerUserAccountUseCase;

    public UsersController(IRegisterUserAccountUseCase registerUserAccountUseCase)
    {
        _registerUserAccountUseCase = registerUserAccountUseCase;
    }

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RequestRegisterUserAccount request)
    {
        _registerUserAccountUseCase.Execute(request);

        return Created();
    }
}
