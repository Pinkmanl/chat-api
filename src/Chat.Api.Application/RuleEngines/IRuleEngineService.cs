using Chat.Api.Domain.Abstractions;
using Chat.Api.Domain.Models;
using RulesEngine.Models;

namespace Chat.Api.Application.RuleEngines;

public interface IRuleEngineService
{
    Task<Result<RuleEngineResult>> ExecuteRuleEngineAsync(
        string sourceFileName,
        string[] outputParams,
        params RuleParameter[] ruleParams);
}
