using Chat.Api.Application.RuleEngines;
using Chat.Api.Domain.Abstractions;
using Chat.Api.Domain.Models;
using Newtonsoft.Json;
using RulesEngine.Models;
using System.Globalization;
using System.Text;

namespace Chat.Api.Infrastructure.RuleEngines;

public class RuleEngineService : IRuleEngineService
{
    public async Task<Result<RuleEngineResult>> ExecuteRuleEngineAsync(
        string sourceFileName,
        string[] outputParams,
        params RuleParameter[] ruleParams)
    {
        var jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates/Rules", sourceFileName);

        var json = await File.ReadAllTextAsync(jsonPath);
        var workflows = JsonConvert.DeserializeObject<Workflow[]>(json);

        var engine = new RulesEngine.RulesEngine(workflows, new ReSettings
        {
            NestedRuleExecutionMode = NestedRuleExecutionMode.Performance
        });
        var ruleResultTree = await engine.ExecuteAllRulesAsync(sourceFileName.Split(".").First(), ruleParams);

        bool isSuccess = true;
        StringBuilder errorMessageBuilder = new();
        var result = new Dictionary<string, object>();

        foreach (var node in ruleResultTree)
        {
            var properties = node.Rule?.Properties;
            if (properties == null) continue;

            isSuccess &= node.IsSuccess;

            if (properties.TryGetValue("CommentKey", out var cellValue)
                && cellValue is string cellKey
                && !string.IsNullOrEmpty(cellKey))
            {
                result[cellKey] = node.IsSuccess ? "Ijobiy" : "Salbiy";
            }

            if (properties.TryGetValue("TitleKey", out var titleCellValue)
                && titleCellValue is string titleKey
                && !string.IsNullOrEmpty(titleKey))
            {
                if (properties.TryGetValue("Title", out object? titleValue))
                {
                    result[titleKey] = titleValue;
                }
                else if (node.ChildResults.Any())
                {
                    // check child category match and return this match title
                    var childResult = node.ChildResults
                        .Where(child => child.ChildResults.Any()
                            && child.ChildResults.Any(
                                ch => ch.Rule.RuleName == "CategoryMatch"
                                    && ch.IsSuccess))
                        .FirstOrDefault();

                    if (childResult is not null)
                    {
                        if (childResult.Rule.Properties.TryGetValue("Title", out titleValue))
                        {
                            result[titleKey] = titleValue;
                        }

                        foreach (var outputParam in outputParams)
                        {
                            if (childResult.Inputs.TryGetValue(outputParam, out var outputValue))
                            {
                                result[outputParam] = outputValue;
                            }
                        }
                    }
                }

                if (!node.IsSuccess)
                    errorMessageBuilder.AppendLine(titleValue?.ToString());
            }

            if (properties.TryGetValue("ResultKey", out var resultCellValue)
                && resultCellValue is string resultKey
                && !string.IsNullOrEmpty(resultKey)
                && node.Inputs.TryGetValue("Result", out var resultValue))
            {
                result[resultKey] = FormatResultValue(resultValue);
            }

            foreach (var outputParam in outputParams)
            {
                if (node.Inputs.TryGetValue(outputParam, out var outputValue))
                {
                    result[outputParam] = outputValue;
                }
            }
        }

        return new RuleEngineResult
        {
            IsSuccess = isSuccess,
            ErrorMessage = errorMessageBuilder.ToString().Trim(),
            Result = result
        };
    }

    private static string FormatResultValue(object resultValue)
    {
        return resultValue switch
        {
            long l => l.ToString("#,0", CultureInfo.InvariantCulture).Replace(",", " "),
            int i => i.ToString("#,0", CultureInfo.InvariantCulture).Replace(",", " "),
            double d => d.ToString("#,0", CultureInfo.InvariantCulture).Replace(",", " "),
            decimal m => m.ToString("#,0", CultureInfo.InvariantCulture).Replace(",", " "),
            _ => resultValue?.ToString() ?? string.Empty
        };
    }
}
