using System;
using Chat.Api.Application.Attributes;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Auth.Contracts
{
    public record CredentialsLoginRequest
    {
        [LocalizedRequired, LocalizedMinLength(4)]
        public required string UserName { get; set; }
        [LocalizedRequired, LocalizedMinLength(6)]
        public required string Password { get; set; }
    }
}
