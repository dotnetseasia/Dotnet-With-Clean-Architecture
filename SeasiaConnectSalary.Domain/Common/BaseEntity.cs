namespace SeasiaConnectSalary.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTimeOffset? ModifiedDate { get; set; }
    public Guid? LastModifiedBy { get; set; }
    public bool? IsDeleted { get; set; }
}