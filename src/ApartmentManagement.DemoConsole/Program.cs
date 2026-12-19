using System.Text;

using ApartmentManagement.Application.DTOs;
using ApartmentManagement.DemoConsole;
using ApartmentManagement.DemoConsole.Commands;
using ApartmentManagement.Domain.Exceptions;

using Microsoft.Extensions.DependencyInjection;

// Çıkış kodları: 0 = başarılı, 1 = iş kuralı/doğrulama hatası, 2 = kullanım hatası, 3 = beklenmeyen hata.
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

try
{
    var options = ConsoleOptions.Parse(args);
    if (options.Command == "help")
    {
        HelpText.Print();
        return 0;
    }

    await using var provider = CompositionRoot.Build(options, out var databasePath, out var modelDirectory);
    var runner = new ServiceRunner(provider.GetRequiredService<IServiceScopeFactory>());
    var commands = new AppCommands(runner, databasePath, modelDirectory);

    // classify ve train veritabanı gerektirmez; diğer komutlar önce veritabanını hazırlar (idempotent).
    if (options.Command is not ("init" or "classify" or "train"))
    {
        await commands.EnsureDatabaseAsync();
    }

    switch (options.Command)
    {
        case "init":
            await commands.InitAsync();
            break;
        case "dashboard":
            await commands.DashboardAsync();
            break;
        case "apartments":
            await commands.ApartmentsAsync(options.GetOption("search"));
            break;
        case "residents":
            await commands.ResidentsAsync(options.GetOption("search"));
            break;
        case "requests":
            await commands.RequestsAsync(ParseFilter(options));
            break;
        case "contacts":
            await commands.ContactsAsync(options.GetOption("search"));
            break;
        case "classify":
            await commands.ClassifyAsync(RequirePositional(options, "classify \"<arıza açıklaması>\""));
            break;
        case "train":
            await commands.TrainAsync();
            break;
        case "report":
            await commands.ReportAsync();
            break;
        case "export-csv":
            var filter = ParseFilter(options);
            await commands.ExportCsvAsync(
                RequirePositional(options, "export-csv <dosya-yolu.csv>", joinAll: false),
                filter == new RequestFilterDto() ? null : filter);
            break;
        case "demo":
            await new DemoScenario(runner).RunAsync();
            break;
        default:
            throw new UsageException($"Bilinmeyen komut: '{options.Command}'. Komut listesi için: help");
    }

    return 0;
}
catch (UsageException ex)
{
    ConsoleOutput.Error(ex.Message);
    Console.Error.WriteLine("Yardım için: dotnet run --project src/ApartmentManagement.DemoConsole -- help");
    return 2;
}
catch (DomainException ex)
{
    // İş kuralı hataları: mesaj Türkçedir ve kullanıcıya gösterilmek üzere yazılmıştır.
    ConsoleOutput.Error(ex.Message);
    return 1;
}
catch (Exception ex)
{
    ConsoleOutput.Error("Beklenmeyen bir hata oluştu. Teknik ayrıntılar aşağıdadır.");
    Console.Error.WriteLine(ex);
    return 3;
}

static RequestFilterDto ParseFilter(ConsoleOptions options) => new(
    EnumInput.ParseCategory(options.GetOption("category")),
    EnumInput.ParsePriority(options.GetOption("priority")),
    EnumInput.ParseStatus(options.GetOption("status")),
    options.GetOption("search"));

// classify için tırnaksız yazılan kelimeler birleştirilir; dosya yolunda yalnızca ilk argüman alınır.
static string RequirePositional(ConsoleOptions options, string usage, bool joinAll = true) =>
    options.Positional.Count > 0 && !string.IsNullOrWhiteSpace(options.Positional[0])
        ? (joinAll ? string.Join(' ', options.Positional) : options.Positional[0])
        : throw new UsageException($"Eksik argüman. Kullanım: {usage}");
