namespace Chat.Api.Application.Helpers;

public interface IHttpContextAccessorService
{
    bool IsRoleAdmin();
    bool InRole(string role);
    long GetId();
    string GetRoles();
    string GetUserIp();
    string GetInnOrPinfl();
    string GetUrlPath();
    string GetLang();
}