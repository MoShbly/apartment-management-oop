using ApartmentManagement.Application.Services;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.ValueObjects;

namespace ApartmentManagement.Application.Tests.Fakes;

/// <summary>Her test için temiz bir sahte ortam: depolar, servisler ve örnek veri ekleme yardımcıları.</summary>
internal sealed class TestEnvironment
{
    private int _phoneSuffix = 10;

    public TestEnvironment()
    {
        ApartmentRepository = new FakeApartmentRepository(Db);
        ResidentRepository = new FakeResidentRepository(Db);
        ManagerRepository = new FakeBuildingManagerRepository(Db);
        RequestRepository = new FakeMaintenanceRequestRepository(Db);
    }

    public FakeDatabase Db { get; } = new();

    public FakeApartmentRepository ApartmentRepository { get; }

    public FakeResidentRepository ResidentRepository { get; }

    public FakeBuildingManagerRepository ManagerRepository { get; }

    public FakeMaintenanceRequestRepository RequestRepository { get; }

    public FakeUnitOfWork UnitOfWork { get; } = new();

    public FakeClassificationService Classifier { get; } = new();

    public ApartmentService ApartmentService => new(ApartmentRepository, ResidentRepository, UnitOfWork);

    public ResidentService ResidentService => new(ResidentRepository, ApartmentRepository, UnitOfWork);

    public MaintenanceRequestService RequestService =>
        new(RequestRepository, ResidentRepository, ApartmentRepository, Classifier, UnitOfWork);

    public DashboardService DashboardService => new(ApartmentRepository, ResidentRepository, RequestRepository);

    public ReportService ReportService => new(RequestRepository);

    public ContactDirectoryService ContactService => new(ResidentRepository, ManagerRepository);

    public Apartment AddApartment(string number = "A-1", int floor = 1, ApartmentStatus status = ApartmentStatus.Vacant)
    {
        var apartment = new Apartment(number, floor, status);
        Db.Add(Db.Apartments, apartment);
        return apartment;
    }

    public Resident AddResident(Apartment apartment, string firstName = "Ayşe", string lastName = "Yılmaz", string? email = null)
    {
        var phone = PhoneNumber.Create($"0555111{_phoneSuffix++:D4}");
        var resident = new Resident(firstName, lastName, phone, apartment.Id, email);
        Db.Add(Db.Residents, resident);
        return resident;
    }

    public BuildingManager AddManager(string firstName = "Mehmet", string lastName = "Kaya")
    {
        var manager = new BuildingManager(firstName, lastName, PhoneNumber.Create("0555 999 88 77"), "Site Yöneticisi");
        Db.Add(Db.Managers, manager);
        return manager;
    }

    public MaintenanceRequest AddRequest(
        Resident resident,
        RequestCategory category = RequestCategory.Elevator,
        RequestPriority priority = RequestPriority.Medium,
        RequestStatus status = RequestStatus.Pending,
        string title = "Asansör çalışmıyor",
        string description = "B blok asansörü 3. katta durdu.",
        RequestCategory? aiCategory = null,
        float? aiConfidence = null)
    {
        var request = new MaintenanceRequest(
            title, description, category, priority, resident.Id, resident.ApartmentId, aiCategory, aiConfidence);
        MoveToStatus(request, status);
        Db.Add(Db.Requests, request);
        return request;
    }

    private static void MoveToStatus(MaintenanceRequest request, RequestStatus status)
    {
        if (status is RequestStatus.InProgress or RequestStatus.Completed)
        {
            request.ChangeStatus(RequestStatus.InProgress);
        }

        if (status is RequestStatus.Completed or RequestStatus.Cancelled)
        {
            request.ChangeStatus(status);
        }
    }
}
