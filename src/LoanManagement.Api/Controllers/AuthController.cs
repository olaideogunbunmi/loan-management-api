using LoanManagement.Application.UseCases.Auth.Login.Command;
using LoanManagement.Application.UseCases.Auth.Register.Command;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace LoanManagement.Api.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUser.Command command)
    {
       var response =  await _mediator.Send(command);

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> login(LoginUser.Command command)
    {
        var response = await _mediator.Send(command);

        return Ok(response);
    }
}
