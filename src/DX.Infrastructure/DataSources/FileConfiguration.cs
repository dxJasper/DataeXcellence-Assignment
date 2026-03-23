namespace DX.Infrastructure.DataSources;

public record FileConfiguration(string FilePath, bool ReadOnly = true);
