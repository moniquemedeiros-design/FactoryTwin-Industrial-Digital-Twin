
namespace FactoryTwin.API.DTOs.Autenticacao
{
    public class LoginRespostaDTO
    {
        public string Token { get; set; } = string.Empty;

        public DateTime Expiracao { get; set; }

        public UsuarioRespostaDTO Usuario { get; set; } = new();
    }
}
