using BI_LSImoveis.Context;
using BI_LSImoveis.Models;
using BI_LSImoveis.Repositories;
using Dapper;
using System.Text;
using System.Threading.Tasks;

public class LSRepository : ILSRepository
{
    private readonly string _connectionString;

    public LSRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("lsimoveis");
    }

    public async Task<IEnumerable<EmpresaDTO>> GetEmpresasAsync()
    {
        using (TConexao con = new TConexao(_connectionString))
        {
            if (con.OpenConnection())
                return await con._conexao.QueryAsync<EmpresaDTO>("SELECT cd_empresa, nm_empresa FROM TB_DIV_Empresa");
            else return null;
        }
    }
}
