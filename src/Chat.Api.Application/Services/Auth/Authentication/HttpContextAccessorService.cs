using Chat.Api.Application.Helpers;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Chat.Api.Application.Services.Auth.Authentication;

public class HttpContextAccessorService(
    IHttpContextAccessor accessor) : IHttpContextAccessorService
{
    public bool IsRoleAdmin()
    {
        return accessor.HttpContext?.User.IsInRole("SysSuperadmin") ?? false;
    }

    public bool InRole(string name)
    {
        return accessor.HttpContext?.User.IsInRole(name) ?? false;
    }

    public long GetId()
    {
        var r = accessor.HttpContext?.User?.FindFirst(CustomClaims.Id);
        return r == null ? -1 : long.Parse(r.Value);
    }

    public string GetRoles()
    {
        var role = accessor.HttpContext?.User.FindFirst(ClaimTypes.Role);
        return role?.Value ?? "";
    }

    public string GetUserIp()
    {
        //https://10xers.medium.com/how-to-get-the-clients-ip-Address-in-net-core-when-behind-an-nginx-reverse-proxy-a128bf2a8450

        var clientIp = accessor.HttpContext?.Request.Headers["X-Real-IP"].ToString();

        if (string.IsNullOrEmpty(clientIp))
        {
            clientIp = accessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
        }

        return clientIp;
    }

    public string GetInnOrPinfl()
    {
        var r = accessor.HttpContext?.User?.FindFirst(CustomClaims.InnOrPinfl);
        return r == null ? "" : r.Value;
    }

    public string GetUrlPath()
    {
        return accessor.HttpContext?.Request.Path;
    }

    public string GetLang()
    {
        var r = accessor.HttpContext?.User?.FindFirst(CustomClaims.Lang);
        return r == null ? "" : r.Value;
    }

    public int GetBankId()
    {
        var r = accessor.HttpContext?.User?.FindFirst(CustomClaims.BankId);
        return r == null ? -1 : int.Parse(r.Value);
    }

    public long? GetOrganizationId()
    {
        var r = accessor.HttpContext?.User?.FindFirst(CustomClaims.OrganizationId);
        return r == null ? null : long.Parse(r.Value);
    }
}
