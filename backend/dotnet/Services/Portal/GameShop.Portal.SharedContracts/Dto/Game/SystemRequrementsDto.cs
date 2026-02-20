namespace GameShop.Portal.SharedContracts.Dto.Game;

public record SystemRequirementsDto(
    string? MinOs, string? MinCpu, string? MinRam, string? MinGpu, string? MinStorage,
    string? RecOs, string? RecCpu, string? RecRam, string? RecGpu, string? RecStorage
);