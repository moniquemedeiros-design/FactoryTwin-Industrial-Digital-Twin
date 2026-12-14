
using FactoryTwin.API.DTOs.Autenticacao;
using FactoryTwin.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace FactoryTwin.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutenticacaoController : ControllerBase
    {
        private readonly IAutenticacaoService _autenticacaoService;

        public AutenticacaoController(
            IAutenticacaoService autenticacaoService)
        {
            _autenticacaoService = autenticacaoService;
        }

        [HttpPost("cadastro")]
        public async Task<IActionResult> Cadastrar(
            [FromBody] CadastroUsuarioDTO dados)
        {
            try
            {
                var usuario = await _autenticacaoService
                    .CadastrarAsync(dados);

                return Created(
                    "api/Autenticacao/cadastro",
                    usuario
                );
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains(
                    "já está cadastrado",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(new
                    {
                        mensagem = ex.Message
                    });
                }

                return BadRequest(new
                {
                    mensagem = ex.Message
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDTO dados)
        {
            try
            {
                var resposta = await _autenticacaoService
                    .LoginAsync(dados);

                if (resposta == null)
                {
                    return Unauthorized(new
                    {
                        mensagem = "E-mail ou senha inválidos."
                    });
                }

                return Ok(resposta);
            }
            catch (Exception)
            {
                return Unauthorized(new
                {
                    mensagem = "E-mail ou senha inválidos."
                });
            }
        }
    }
}
