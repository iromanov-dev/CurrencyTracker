using CurrencyLoader.Cbr;
using Database.EfCore;
using Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CurrencyLoader;

public sealed class Worker(
    IServiceScopeFactory scopeFactory,
    IOptions<CbrOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.Interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SyncAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Не удалось обновить курсы ЦБ");
            }

            try
            {
                if (!await timer.WaitForNextTickAsync(stoppingToken))
                {
                    break;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task SyncAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var cbrClient = scope.ServiceProvider.GetRequiredService<CbrClient>();
        var rates = await cbrClient.GetRatesAsync(cancellationToken);

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var existing = await db.Currencies.ToDictionaryAsync(currency => currency.Name, cancellationToken);

        foreach (var rate in rates)
        {
            if (existing.TryGetValue(rate.Code, out var currency))
            {
                currency.Rate = rate.Rate;
                continue;
            }

            db.Currencies.Add(new CurrencyEntity
            {
                Name = rate.Code,
                Rate = rate.Rate
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Обновлены курсы ЦБ: {Count}", rates.Count);
    }
}
