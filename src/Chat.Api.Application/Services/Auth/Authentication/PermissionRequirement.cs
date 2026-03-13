using Chat.Api.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Chat.Api.Application.Services.Auth.Authentication;

public class PermissionRequirement(EnumPermission permission) : IAuthorizationRequirement
{
    public EnumPermission Permission { get; private set; } = permission;
}   