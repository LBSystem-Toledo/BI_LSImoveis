using BI_LSImoveis.Models;

namespace BI_LSImoveis.Repositories
{
    public interface ILSRepository
    {
        Task<IEnumerable<EmpresaDTO>> GetEmpresasAsync();
    }
}
