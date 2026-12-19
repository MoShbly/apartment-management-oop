using Microsoft.Extensions.DependencyInjection;

namespace ApartmentManagement.DemoConsole;

/// <summary>
/// Her kullanıcı işlemi için YENİ bir DI kapsamı (scope) açar, servisi çözer, işlemi çalıştırır ve kapsamı kapatır.
/// Neden? Servisler, depolar ve DbContext "Scoped" kayıtlıdır. Bir işlem hata verirse (örn. geçersiz durum geçişi)
/// o kapsamdaki DbContext yarım değişmiş bir nesneyi izliyor olabilir; kapsam kapatıldığı için bu durum
/// sonraki işleme taşınmaz.
/// </summary>
public sealed class ServiceRunner
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ServiceRunner(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    /// <summary>Sonuç döndüren işlem (örn. listeleme, oluşturma).</summary>
    public async Task<TResult> RunAsync<TService, TResult>(Func<TService, Task<TResult>> operation)
        where TService : notnull
    {
        ArgumentNullException.ThrowIfNull(operation);
        await using var scope = _scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<TService>();
        return await operation(service);
    }

    /// <summary>Sonuç döndürmeyen işlem (örn. silme).</summary>
    public async Task RunAsync<TService>(Func<TService, Task> operation)
        where TService : notnull
    {
        ArgumentNullException.ThrowIfNull(operation);
        await using var scope = _scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<TService>();
        await operation(service);
    }
}
