
using System.Collections.Generic;
using System.Threading.Tasks;
using FactoryTwin.API.DTOs.Simulacao;

namespace FactoryTwin.API.Interfaces
{
    public interface IResultadoService
    {
        Task<IEnumerable<ResultadoDTO>> ObterTodosAsync();
        Task<ResultadoDTO?> ObterPorIdAsync(int id);
        Task<ResultadoDTO> CriarAsync(ResultadoDTO dados);
        Task<bool> RemoverAsync(int id);
    }
}
