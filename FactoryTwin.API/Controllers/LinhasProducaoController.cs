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
    public class LinhasProducaoController : ControllerBase
    {
        private readonly FactoryTwinContext _context;

        public LinhasProducaoController(FactoryTwinContext context)
        {
            _context = context;
        }

        private static LinhaProducaoDTO MapearLinha(LinhaProducao linha)
        {
            return new LinhaProducaoDTO
            {
                Id = linha.Id,
                Nome = linha.Nome,
                Descricao = linha.Descricao,
                Ativa = linha.Ativa,
                DataCriacao = linha.DataCriacao
            };
        }

        // GET: api/LinhasProducao
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LinhaProducaoDTO>>> GetLinhas()
        {
            var linhas = await _context.LinhasProducao
                .Select(l => new LinhaProducaoDTO
                {
                    Id = l.Id,
                    Nome = l.Nome,
                    Descricao = l.Descricao,
                    Ativa = l.Ativa,
                    DataCriacao = l.DataCriacao
                })
                .ToListAsync();

            return Ok(linhas);
        }

        // GET: api/LinhasProducao/1
        [HttpGet("{id}")]
        public async Task<ActionResult<LinhaProducaoDTO>> GetLinha(int id)
        {
            var linha = await _context.LinhasProducao
                .Where(l => l.Id == id)
                .Select(l => new LinhaProducaoDTO
                {
                    Id = l.Id,
                    Nome = l.Nome,
                    Descricao = l.Descricao,
                    Ativa = l.Ativa,
                    DataCriacao = l.DataCriacao
                })
                .FirstOrDefaultAsync();

            if (linha == null)
                return NotFound();

            return Ok(linha);
        }

        // POST: api/LinhasProducao
        [HttpPost]
        public async Task<ActionResult<LinhaProducaoDTO>> CriarLinha(
            LinhaProducao linha)
        {
            _context.LinhasProducao.Add(linha);
            await _context.SaveChangesAsync();

            var resposta = MapearLinha(linha);

            return CreatedAtAction(
                nameof(GetLinha),
                new { id = linha.Id },
                resposta
            );
        }

        // PUT: api/LinhasProducao/1
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarLinha(
            int id,
            LinhaProducao linha)
        {
            if (id != linha.Id)
                return BadRequest();

            var linhaExistente = await _context.LinhasProducao
                .FindAsync(id);

            if (linhaExistente == null)
                return NotFound();

            linhaExistente.Nome = linha.Nome;
            linhaExistente.Descricao = linha.Descricao;
            linhaExistente.Ativa = linha.Ativa;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.LinhasProducao.AnyAsync(l => l.Id == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        // DELETE: api/LinhasProducao/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> ExcluirLinha(int id)
        {
            var linha = await _context.LinhasProducao.FindAsync(id);

            if (linha == null)
                return NotFound();

            _context.LinhasProducao.Remove(linha);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
