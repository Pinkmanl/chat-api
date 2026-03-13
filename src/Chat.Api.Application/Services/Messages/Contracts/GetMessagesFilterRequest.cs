using Chat.Api.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Messages.Contracts;

public record GetMessagesFilterRequest(int RoomId,
                                        string? SearchTerm) : BaseFilter
{
}