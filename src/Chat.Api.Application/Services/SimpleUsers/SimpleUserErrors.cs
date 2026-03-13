using Chat.Api.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.SimpleUsers;

public class SimpleUserErrors
{
    public static readonly Error Exists = Error.Exists(
    "SimpleUser.UsernameExists.");

    public static readonly Error NotFound = Error.NotFound(
    "SimpleUser.NotFound.");

    public static readonly Error ErrorPassword = Error.Failure(
    "SimpleUser.ErrorPassword.");
}