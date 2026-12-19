using Microsoft.Extensions.DependencyInjection;

namespace ApartmentManagement.Desktop.Common;

/// <summary>
/// Her kullanıcı işlemi (buton tıklaması) için YENİ bir DI kapsamı (scope) açar, servisi çözer,
/// işlemi çalıştırır ve kapsamı kapatır.
/// Neden? Servisler, depolar ve DbContext "Scoped" kayıtlıdır. Bir form boyunca tek bir DbContext tutulursa,
/// hatalı bir düzenleme (örn. reddedilen kayıt) yarım değişmiş bir nesneyi izlemede bırakır ve sonraki
/// kaydetmeleri bozar. Kısa ömürlü kapsam bu riski ortadan kaldırır.
/// </summary>
public sealed class ServiceRunner
{
    private readonly IServiceScopeFactory _scopeFactory;

    public ServiceRunner(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    /// <summary>Sonuç döndüren işlem (listeleme, oluşturma, güncelleme...).</summary>
    public async Task<TResult> RunAsync<TService, TResult>(Func<TService, Task<TResult>> operation)
        where TService : notnull
    {
        ArgumentNullException.ThrowIfNull(operation);
        await using var scope = _scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<TService>();
        return await operation(service);
    }

    /// <summary>Sonuç döndürmeyen işlem (silme...).</summary>
    public async Task RunAsync<TService>(Func<TService, Task> operation)
        where TService : notnull
    {
        ArgumentNullException.ThrowIfNull(operation);
        await using var scope = _scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<TService>();
        await operation(service);
    }
}
