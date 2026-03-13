using Chat.Api.Application.Services.Messages.Contracts;
using Chat.Api.Domain.Abstractions;
using Chat.Api.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Api.Application.Services.Messages;

public interface IMessageService
{
    Task<Result<MessageResponse>> SendMessageAsync(MessageRequest request);
    Task<Result<PagedList<MessageResponse>>> GetMessages(GetMessagesFilterRequest request);
    Task<Result<MessageResponse>> UpdateAsync(int id, UpdateMessageRequest request);
    Task<Result> DeleteAsync(int id);
}