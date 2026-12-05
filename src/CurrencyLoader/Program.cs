using CurrencyLoader;
using CurrencyLoader.Cbr;
using Database.EfCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddAppDatabase(builder.Configuration);
builder.Services.Configure<CbrOptions>(builder.Configuration.GetSection(CbrOptions.SectionName));
builder.Services.AddHttpClient<CbrClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
