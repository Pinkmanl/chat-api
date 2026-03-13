using Chat.Api.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Chat.Api.Application.Services.Auth.Authentication;

public class HasPermissionAttribute(EnumPermission permission) :
    AuthorizeAttribute(permission.ToString());