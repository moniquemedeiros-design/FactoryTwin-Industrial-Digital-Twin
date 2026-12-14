
using System.Collections.Generic;
using System.Threading.Tasks;
using FactoryTwin.API.DTOs.Producao;

namespace FactoryTwin.API.Interfaces
{
    public interface IMaquinaService
    {
        Task<IEnumerable<MaquinaDTO>> ObterTodasAsync();
        Task<MaquinaDTO?> ObterPorIdAsync(int id);
        Task<MaquinaDTO> CriarAsync(MaquinaDTO dados);
        Task<bool> AtualizarAsync(int id, MaquinaDTO dados);
        Task<bool> RemoverAsync(int id);
    }
}
