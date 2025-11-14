using SeasiaConnectSalary.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace SeasiaConnectSalary.Domain.Entities;

public sealed class User : BaseEntity
{
    public string Email { get; set; }
    public string Name { get; set; }
    public string Password { get; set; }
    public Guid RoleId { get; set; }
    [ForeignKey("RoleId")]
    public Role Role { get; set; }
    public bool IsPasswordChanged { get; set; }
}