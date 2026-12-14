
using System.Collections.Generic;
using System.Threading.Tasks;
using FactoryTwin.API.DTOs.Producao;

namespace FactoryTwin.API.Interfaces
{
    public interface ILinhaProducaoService
    {
        Task<IEnumerable<LinhaProducaoDTO>> ObterTodasAsync();
        Task<LinhaProducaoDTO?> ObterPorIdAsync(int id);
        Task<LinhaProducaoDTO> CriarAsync(LinhaProducaoDTO dados);
        Task<bool> AtualizarAsync(int id, LinhaProducaoDTO dados);
        Task<bool> RemoverAsync(int id);
    }
}
