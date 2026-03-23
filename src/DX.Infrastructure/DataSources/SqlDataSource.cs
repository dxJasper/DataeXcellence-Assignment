using DX.Core.Abstractions;
using DX.Core.Types;

namespace DX.Infrastructure.DataSources;

public class SqlDataSource : DataSourceBase<SqlConfiguration>
{
    public SqlDataSource(string name, SqlConfiguration config) : base(name, config) { }

    // TODO: Implementeer ConnectCoreAsync
    //   - Simuleer verbinding (Task.Delay)
    //   - Valideer ConnectionString is niet leeg
    //   - Return SuccessResult met connectie-info
    protected override Task<DataSourceResult> ConnectCoreAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    // TODO: Implementeer GetDataCoreAsync
    //   - Valideer query: moet beginnen met SELECT, INSERT, UPDATE, DELETE of EXEC
    //   - Gooi InvalidQueryException voor ongeldige queries
    //   - Return mock data als SuccessResult
    //   - Simuleer timeout als query "slow" bevat (return RetryableError)
    protected override Task DisconnectCoreAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }
    
    // TODO: Implementeer DisconnectCoreAsync
    //   - Log SQL-specifieke cleanup info
    protected override Task<DataSourceResult> GetDataCoreAsync(string query, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
