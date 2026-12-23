using LoanManagement.Application.UseCases.Loans.Command;
using LoanManagement.Application.UseCases.Loans.Queries;
using LoanManagement.Core.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.Api.Controllers;

[Route("api/loans")]
[ApiController]
public class LoanController : ControllerBase
{
    private readonly IMediator _mediator;
    public LoanController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.CanCreateLoan)]
    public async Task<ActionResult> Create(CreateLoan.Command command)
    {       
        var response =  await _mediator.Send(command);

        return Ok(response);
    }


    [HttpPost("review")]
    [Authorize(Policy = AppPolicies.CanReviewLoan)]
    public async Task<ActionResult> Review()
    {
        var command = new ReviewLoans.Command();
        var response = await _mediator.Send(command);

        return Ok(response);
    }


    [HttpPost("capture")]
    [Authorize(Policy = AppPolicies.CanApproveLoan)]
    public async Task<IActionResult> Capture()
    {
        var command = new CaptureLoans.Command();
        var response = await _mediator.Send(command);

        return Ok(response);
    }


    [HttpGet] 
    [Authorize(Policy = AppPolicies.CanViewLoans)]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetLoans.Query();
        var response = await _mediator.Send(query);

        return Ok(response);
    }
}
