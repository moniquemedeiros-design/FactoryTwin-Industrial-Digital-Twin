using FactoryTwin.API.Data;
using FactoryTwin.API.Models;
using FactoryTwin.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryTwin.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ParametrosProducaoController : ControllerBase
    {
        private readonly FactoryTwinContext _context;

        public ParametrosProducaoController(FactoryTwinContext context)
        {
            _context = context;
        }

        private static ParametrosProducaoDTO MapearParametro(
            ParametrosProducao parametro)
        {
            return new ParametrosProducaoDTO
            {
                Id = parametro.Id,
                LinhaProducaoId = parametro.LinhaProducaoId,
                NomeLinhaProducao = parametro.LinhaProducao?.Nome,
                MetaProducao = parametro.MetaProducao,
                TempoDisponivelMinutos = parametro.TempoDisponivelMinutos,
                TaxaDefeitos = parametro.TaxaDefeitos,
                Disponibilidade = parametro.Disponibilidade,
                DataAtualizacao = parametro.DataAtualizacao
            };
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParametrosProducaoDTO>>> GetParametros()
        {
            var parametros = await _context.ParametrosProducao
                .Include(p => p.LinhaProducao)
                .ToListAsync();

            return parametros.Select(MapearParametro).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ParametrosProducaoDTO>> GetParametro(int id)
        {
            var parametro = await _context.ParametrosProducao
                .Include(p => p.LinhaProducao)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parametro == null)
                return NotFound();

            return MapearParametro(parametro);
        }

        [HttpPost]
        public async Task<ActionResult<ParametrosProducaoDTO>> CriarParametro(
            ParametrosProducao parametro)
        {
            var linhaExiste = await _context.LinhasProducao
                .AnyAsync(l => l.Id == parametro.LinhaProducaoId);

            if (!linhaExiste)
                return BadRequest("A linha de produção informada não existe.");

            parametro.LinhaProducao = null;

            _context.ParametrosProducao.Add(parametro);
            await _context.SaveChangesAsync();

            var parametroSalvo = await _context.ParametrosProducao
                .Include(p => p.LinhaProducao)
                .FirstAsync(p => p.Id == parametro.Id);

            return CreatedAtAction(
                nameof(GetParametro),
                new { id = parametro.Id },
                MapearParametro(parametroSalvo)
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarParametro(
            int id, ParametrosProducao parametro)
        {
            if (id != parametro.Id)
                return BadRequest();

            var linhaExiste = await _context.LinhasProducao
                .AnyAsync(l => l.Id == parametro.LinhaProducaoId);

            if (!linhaExiste)
                return BadRequest("A linha de produção informada não existe.");

            var existente = await _context.ParametrosProducao
                .FindAsync(id);

            if (existente == null)
                return NotFound();

            existente.LinhaProducaoId = parametro.LinhaProducaoId;
            existente.MetaProducao = parametro.MetaProducao;
            existente.TempoDisponivelMinutos = parametro.TempoDisponivelMinutos;
            existente.TaxaDefeitos = parametro.TaxaDefeitos;
            existente.Disponibilidade = parametro.Disponibilidade;
            existente.DataAtualizacao = DateTime.Now;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> ExcluirParametro(int id)
        {
            var parametro = await _context.ParametrosProducao.FindAsync(id);

            if (parametro == null)
                return NotFound();

            _context.ParametrosProducao.Remove(parametro);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
