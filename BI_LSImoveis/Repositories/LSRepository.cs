using BI_LSImoveis.Context;
using BI_LSImoveis.Models;
using BI_LSImoveis.Repositories;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

public class LSRepository : ILSRepository
{
    private readonly string _connectionString;

    public LSRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("lsimoveis");
    }


    
   


}
