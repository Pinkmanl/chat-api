using System.ComponentModel.DataAnnotations.Schema;
using Chat.Api.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace Chat.Api.Domain.Entities;

[Index(nameof(UserId))]
public class RefreshToken : AuditableModelBase<long>
{
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }
    public virtual SimpleUser User { get; set; } = default!;

    public string TokenHash { get; set; } = default!;
    public DateTime ExpiryDate { get; set; }
    public bool IsRevoked { get; set; }
}