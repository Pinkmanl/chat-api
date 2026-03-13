using Chat.Api.Application.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Auth.Contracts;

public record AddUserRequest
{
    [LocalizedRequired, LocalizedMaxLength(100)]
    public required string FirstName { get; set; }

    [LocalizedRequired, LocalizedMaxLength(100)]
    public required string LastName { get; set; }

    [LocalizedRequired, LocalizedMaxLength(100)]
    public required string MiddleName { get; set; }

    [LocalizedLocalPhone]
    public string? Phone { get; set; }

    [LocalizedRequired, LocalizedMaxLength(14)]
    public required string Pinfl { get; set; }

    public List<int> Roles { get; set; } = new();

    [LocalizedRequired, LocalizedMinLength(5), LocalizedMaxLength(50)]
    public required string Username { get; set; }

    [LocalizedRequired, LocalizedMinLength(8), LocalizedMaxLength(50)]
    public required string Password { get; set; }
}
