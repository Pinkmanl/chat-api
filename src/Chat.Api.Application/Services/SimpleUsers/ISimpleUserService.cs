using Chat.Api.Application.Services.Auth.Contracts;
using Chat.Api.Application.Services.SimpleUsers.Contracts;
using Chat.Api.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.SimpleUsers;

public interface ISimpleUserService
{
    Task<Result<TokenResponse>> SingIn(SimpleUserRequest request);
    Task<Result<TokenResponse>> LogIn(SimpleUserRequest request);
    Task<Result<PagedList<SimpleUserResponse>>> GetAllAsync(SimpleUserFilterRequest request);
}