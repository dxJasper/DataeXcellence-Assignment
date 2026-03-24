namespace DX.Infrastructure.DataSources;

public record SqlConfiguration(string ConnectionString, int CommandTimeoutSeconds = 30);
