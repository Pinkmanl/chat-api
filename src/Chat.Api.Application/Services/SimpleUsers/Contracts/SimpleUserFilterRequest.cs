using Chat.Api.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.SimpleUsers.Contracts;

public record SimpleUserFilterRequest(string? SearchTerm) : BaseFilter 
{
}