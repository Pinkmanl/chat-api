using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Messages.Contracts;

public record MessageRequest
{
    public int RoomId { get; set; }
    public string Description { get; set; }
}