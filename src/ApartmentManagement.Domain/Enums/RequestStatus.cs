namespace ApartmentManagement.Domain.Enums;

/// <summary>Talebin yaşam döngüsündeki durumu. Geçiş kuralları <see cref="Entities.MaintenanceRequest"/> içinde tanımlıdır.</summary>
public enum RequestStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}
