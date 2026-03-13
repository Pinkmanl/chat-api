using System.Reflection;
using Chat.Api.Application.Services.Auth.Authentication;
using Chat.Api.Domain.Enums;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Chat.Api.Filters;

public class PermissionFilter : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        var hasPermissionAttribute = context.MethodInfo.GetCustomAttribute<HasPermissionAttribute>();

        if(hasPermissionAttribute is {})
        {
            if (Enum.TryParse(hasPermissionAttribute.Policy, out EnumPermission permission))
            {
                operation.Description += $"REQUIRED PERMISSION ID: { (int)permission }";
            }
        }
    }
}