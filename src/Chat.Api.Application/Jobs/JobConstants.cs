namespace Chat.Api.Application.Jobs;

public static class JobConstants
{
    public const string PrepareScoringJob = "scoring-prepare";
    public const string ExecuteScoringJob = "scoring-execute";
    public const string SyncLoanStatusJob = "bank-sync-loan-status";
    public const string SyncLoanInfoJob = "bank-sync-loan-info";
    public const string SyncLoanScheduleJob = "bank-sync-loan-schedules";
    public const string SyncLoanAccountsJob = "bank-sync-loan-accounts";
    
    public const string ProcessScoringPaymentStatusesJob = "scoring-payment-statuses-process";
    public const string ProcessRegistryPaymentStatusesJob = "registry-payment-statuses-process";
}
