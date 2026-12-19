using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Domain.Exceptions;

/// <summary>İzin verilmeyen talep durumu geçişi (örn. Tamamlandı → Beklemede).</summary>
public sealed class InvalidStatusTransitionException : DomainException
{
    public InvalidStatusTransitionException(RequestStatus from, RequestStatus to)
        : base(BuildMessage(from, to))
    {
        From = from;
        To = to;
    }

    public RequestStatus From { get; }

    public RequestStatus To { get; }

    private static string BuildMessage(RequestStatus from, RequestStatus to) => from switch
    {
        RequestStatus.Completed => "Tamamlanan bir talebin durumu değiştirilemez.",
        RequestStatus.Cancelled => "İptal edilen bir talebin durumu değiştirilemez.",
        _ => $"'{from.ToDisplayName()}' durumundaki bir talep '{to.ToDisplayName()}' durumuna geçirilemez."
    };
}
