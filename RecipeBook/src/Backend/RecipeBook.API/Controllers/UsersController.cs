using Microsoft.AspNetCore.Mvc;
using RecipeBook.Application.UseCases.User.Register;
using RecipeBook.Communication.Requests;

namespace RecipeBook.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RequestRegisterUserAccount request)
    {
        var useCase = new RegisterUserAccountUseCase();
        useCase.Execute(request);

        return Created();
    }
}
