using Chat.Api.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Auth.Contracts
{
    public record TokenResponse
    {
        public string AccessToken { get; set; } = default!;
        public DateTime ExpireDate { get; set; } = default!;
    }
}
