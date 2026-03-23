using DX.Core.Abstractions;
using DX.Core.Types;

namespace DX.Infrastructure.DataSources;

public class ApiDataSource : DataSourceBase<ApiConfiguration>
{
    public ApiDataSource(string name, ApiConfiguration config) : base(name, config) { }

    public void AddHeader(string key, string value) { /* ... */ }

    protected override Task<DataSourceResult> ConnectCoreAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    protected override Task DisconnectCoreAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    protected override Task<DataSourceResult> GetDataCoreAsync(string query, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    // TODO: Implementeer ConnectCoreAsync
    //   - Valideer BaseUrl formaat (moet geldig URI zijn)
    //   - Simuleer health check
    //   - Return resultaat

    // TODO: Implementeer GetDataCoreAsync
    //   - Behandel query als endpoint path (bv. "/users", "/orders/123")
    //   - Valideer dat path begint met "/"
    //   - Return mock JSON data als string in SuccessResult
    //   - Simuleer 404 als path "/notfound" bevat (return ErrorResult)
    //   - Simuleer rate limit als path "/ratelimit" bevat (return RetryableError)
}
