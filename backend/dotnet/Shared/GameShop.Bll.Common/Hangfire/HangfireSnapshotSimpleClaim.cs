namespace GameShop.Bll.Common.Hangfire;

public class HangfireSnapshotSimpleClaim
{
    public required string Type { get; init; }
    
    public required string Value { get; init; }
}