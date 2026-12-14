
using System.Collections.Generic;
using System.Threading.Tasks;
using FactoryTwin.API.DTOs.Producao;

namespace FactoryTwin.API.Interfaces
{
    public interface IEstacaoService
    {
        Task<IEnumerable<EstacaoDTO>> ObterTodasAsync();
        Task<EstacaoDTO?> ObterPorIdAsync(int id);
        Task<EstacaoDTO> CriarAsync(EstacaoDTO dados);
        Task<bool> AtualizarAsync(int id, EstacaoDTO dados);
        Task<bool> RemoverAsync(int id);
    }
}
