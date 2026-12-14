
using System.Threading.Tasks;
using FactoryTwin.API.DTOs.Autenticacao;

namespace FactoryTwin.API.Interfaces
{
    public interface IAutenticacaoService
    {
        Task<UsuarioRespostaDTO> CadastrarAsync(CadastroUsuarioDTO dados);

        Task<LoginRespostaDTO?> LoginAsync(LoginDTO dados);
    }
}
