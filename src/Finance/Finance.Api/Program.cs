using Database.EfCore;
using BuildingBlocks.Api;
using Finance.Application;
using Finance.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAppDatabase(builder.Configuration);
builder.Services.AddFinanceApplication();
builder.Services.AddFinanceInfrastructure();
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddAppAuthentication(builder.Configuration);
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddAppSwagger("Finance");

var app = builder.Build();
app.UseAppSwagger();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
