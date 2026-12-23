using LoanManagement.Api.ExceptionHandlers;
using LoanManagement.Api.Extensions;
using LoanManagement.Application.Extensions;
using LoanManagement.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("Config/database.json", optional: false, reloadOnChange: true);
builder.Configuration.AddJsonFile("Config/jwt.json", optional: false, reloadOnChange: true);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddControllers();

builder.Services.AddSwaggerDocumentation();

builder.Services.AddInfrastructureService(builder.Configuration);

builder.Services.AddApplicationService();

var app = builder.Build();

app.UseExceptionHandler();

app.UseSwaggerDocumentation();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

await app.SyncRolesAsync();

app.Run();
