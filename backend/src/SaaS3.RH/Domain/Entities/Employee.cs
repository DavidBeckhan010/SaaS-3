using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Enums;

namespace SaaS3.RH.Domain.Entities;

public class Employee : AggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Document { get; set; }
    public string? Phone { get; set; }
    public DateTime? BirthDate { get; set; }
    public EmployeeType Type { get; set; } = EmployeeType.Employee;
    public EmployeeStatus Status { get; set; } = EmployeeStatus.PreRegistration;

    public Guid? DepartmentId { get; set; }
    public Guid? PositionId { get; set; }
    public Guid? ManagerId { get; set; }

    public DateTime? HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }

    public Guid? UserId { get; set; }
    public Guid? PreRegistrationId { get; set; }
}
