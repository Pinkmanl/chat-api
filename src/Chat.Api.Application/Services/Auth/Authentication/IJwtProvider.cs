using Chat.Api.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;

namespace Chat.Api.Application.Services.Auth.Authentication
{
    public interface IJwtProvider
    {
        JwtSecurityToken GenerateAccessToken(SimpleUser user);
    }
}
