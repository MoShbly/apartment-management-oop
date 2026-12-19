using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Application.Services;

using Microsoft.Extensions.DependencyInjection;

namespace ApartmentManagement.Application;

/// <summary>
/// Bağımlılık enjeksiyonu (DI) kaydı: "arayüz → sınıf" eşleşmeleri tek yerde yapılır.
/// Program.cs yalnızca services.AddApplication() çağırır. Scoped: her kapsam (scope) için bir örnek;
/// depolar ve DbContext ile aynı yaşam süresini paylaşır.
/// Not: IRequestClassificationService burada kaydedilmez; AI projesi (AddAiClassification) kaydeder.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IApartmentService, ApartmentService>();
        services.AddScoped<IResidentService, ResidentService>();
        services.AddScoped<IMaintenanceRequestService, MaintenanceRequestService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IContactDirectoryService, ContactDirectoryService>();
        return services;
    }
}
