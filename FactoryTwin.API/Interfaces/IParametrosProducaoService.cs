
using System.Threading.Tasks;
using FactoryTwin.API.DTOs.Producao;

namespace FactoryTwin.API.Interfaces
{
    public interface IParametrosProducaoService
    {
        Task<ParametrosProducaoDTO?> ObterPorLinhaAsync(int linhaProducaoId);
        Task<ParametrosProducaoDTO> SalvarAsync(ParametrosProducaoDTO dados);
    }
}
