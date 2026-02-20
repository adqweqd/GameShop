using GameShop.Users.Contracts.ValueObjects;

namespace GameShop.Bll.Common.Hangfire;

public class HangfireHttpContextSnapshot
{
    public required UserContext UserContext { get; init; }
    
    public required List<HangfireSnapshotSimpleClaim> Claims { get; init; }
}