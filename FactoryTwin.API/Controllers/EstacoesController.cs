using FactoryTwin.API.Data;
using FactoryTwin.API.DTOs;
using FactoryTwin.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryTwin.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EstacoesController : ControllerBase
    {
        private readonly FactoryTwinContext _context;

        public EstacoesController(FactoryTwinContext context)
        {
            _context = context;
        }

        // GET: api/Estacoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstacaoDTO>>> GetEstacoes()
        {
            var estacoes = await _context.Estacoes
                .Select(e => new EstacaoDTO
                {
                    Id = e.Id,
                    Nome = e.Nome,
                    Descricao = e.Descricao,
                    LinhaProducaoId = e.LinhaProducaoId,
                    NomeLinhaProducao = e.LinhaProducao != null
                        ? e.LinhaProducao.Nome
                        : null,
                    Ativa = e.Ativa
                })
                .ToListAsync();

            return Ok(estacoes);
        }

        // GET: api/Estacoes/1
        [HttpGet("{id}")]
        public async Task<ActionResult<EstacaoDTO>> GetEstacao(int id)
        {
            var estacao = await _context.Estacoes
                .Where(e => e.Id == id)
                .Select(e => new EstacaoDTO
                {
                    Id = e.Id,
                    Nome = e.Nome,
                    Descricao = e.Descricao,
                    LinhaProducaoId = e.LinhaProducaoId,
                    NomeLinhaProducao = e.LinhaProducao != null
                        ? e.LinhaProducao.Nome
                        : null,
                    Ativa = e.Ativa
                })
                .FirstOrDefaultAsync();

            if (estacao == null)
                return NotFound();

            return Ok(estacao);
        }

        // POST: api/Estacoes
        [HttpPost]
        public async Task<ActionResult<EstacaoDTO>> CriarEstacao(Estacao estacao)
        {
            var linhaExiste = await _context.LinhasProducao
                .AnyAsync(l => l.Id == estacao.LinhaProducaoId);

            if (!linhaExiste)
                return BadRequest("A linha de produção informada não existe.");

            estacao.LinhaProducao = null;

            _context.Estacoes.Add(estacao);
            await _context.SaveChangesAsync();

            var resposta = new EstacaoDTO
            {
                Id = estacao.Id,
                Nome = estacao.Nome,
                Descricao = estacao.Descricao,
                LinhaProducaoId = estacao.LinhaProducaoId,
                Ativa = estacao.Ativa
            };

            return CreatedAtAction(
                nameof(GetEstacao),
                new { id = estacao.Id },
                resposta
            );
        }

        // PUT: api/Estacoes/1
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarEstacao(
            int id, Estacao estacao)
        {
            if (id != estacao.Id)
                return BadRequest();

            var linhaExiste = await _context.LinhasProducao
                .AnyAsync(l => l.Id == estacao.LinhaProducaoId);

            if (!linhaExiste)
                return BadRequest("A linha de produção informada não existe.");

            var estacaoExistente = await _context.Estacoes
                .FindAsync(id);

            if (estacaoExistente == null)
                return NotFound();

            estacaoExistente.Nome = estacao.Nome;
            estacaoExistente.Descricao = estacao.Descricao;
            estacaoExistente.LinhaProducaoId = estacao.LinhaProducaoId;
            estacaoExistente.Ativa = estacao.Ativa;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Estacoes/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> ExcluirEstacao(int id)
        {
            var estacao = await _context.Estacoes.FindAsync(id);

            if (estacao == null)
                return NotFound();

            _context.Estacoes.Remove(estacao);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
