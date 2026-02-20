namespace GameShop.Portal.SharedContracts.Requests.Games;

public record CreateSystemRequirement(
    string? MinOs,
    string? MinCpu,
    string? MinRam,
    string? MinGpu,
    string? MinStorage,
    
    string? RecOs,
    string? RecCpu,
    string? RecRam,
    string? RecGpu,
    string? RecStorage );