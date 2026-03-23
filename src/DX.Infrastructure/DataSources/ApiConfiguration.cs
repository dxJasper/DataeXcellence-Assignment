namespace DX.Infrastructure.DataSources;

public record ApiConfiguration(string BaseUrl, Dictionary<string, string>? DefaultHeaders = null);
