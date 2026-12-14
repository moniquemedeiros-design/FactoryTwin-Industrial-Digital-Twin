
using System.Collections.Generic;
using System.Threading.Tasks;
using FactoryTwin.API.DTOs.Producao;

namespace FactoryTwin.API.Interfaces
{
    public interface IHistoricoProducaoService
    {
        Task<IEnumerable<HistoricoProducaoDTO>> ObterTodosAsync();
        Task<HistoricoProducaoDTO?> ObterPorIdAsync(int id);
        Task<HistoricoProducaoDTO> CriarAsync(HistoricoProducaoDTO dados);
        Task<bool> RemoverAsync(int id);
    }
}
