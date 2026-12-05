using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/user/v1/swagger.json", "User");
        options.SwaggerEndpoint("/swagger/finance/v1/swagger.json", "Finance");
    });
}

app.MapReverseProxy();

app.Run();
