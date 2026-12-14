
using System.Collections.Generic;
using System.Threading.Tasks;
using FactoryTwin.API.DTOs.Simulacao;

namespace FactoryTwin.API.Interfaces
{
    public interface ISimulacaoService
    {
        Task<IEnumerable<SimulacaoDTO>> ObterTodasAsync();
        Task<SimulacaoDTO?> ObterPorIdAsync(int id);
        Task<SimulacaoDTO> CriarAsync(SimulacaoDTO dados);
        Task<bool> AtualizarAsync(int id, SimulacaoDTO dados);
        Task<bool> RemoverAsync(int id);
    }
}
