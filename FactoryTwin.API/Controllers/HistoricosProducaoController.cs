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
    public class HistoricosProducaoController : ControllerBase
    {
        private readonly FactoryTwinContext _context;

        public HistoricosProducaoController(FactoryTwinContext context)
        {
            _context = context;
        }

        private static HistoricoProducaoDTO MapearHistorico(
            HistoricoProducao historico)
        {
            return new HistoricoProducaoDTO
            {
                Id = historico.Id,
                LinhaProducaoId = historico.LinhaProducaoId,
                NomeLinhaProducao = historico.LinhaProducao?.Nome,
                QuantidadeProduzida = historico.QuantidadeProduzida,
                QuantidadeDefeituosa = historico.QuantidadeDefeituosa,
                TempoProducaoMinutos = historico.TempoProducaoMinutos,
                DataRegistro = historico.DataRegistro,
                Observacoes = historico.Observacoes
            };
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistoricoProducaoDTO>>> GetHistoricos()
        {
            var historicos = await _context.HistoricosProducao
                .Include(h => h.LinhaProducao)
                .ToListAsync();

            return historicos.Select(MapearHistorico).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HistoricoProducaoDTO>> GetHistorico(int id)
        {
            var historico = await _context.HistoricosProducao
                .Include(h => h.LinhaProducao)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (historico == null)
                return NotFound();

            return MapearHistorico(historico);
        }

        [HttpPost]
        public async Task<ActionResult<HistoricoProducaoDTO>> CriarHistorico(
            CriarHistoricoProducaoDTO dto)
        {
            var linhaExiste = await _context.LinhasProducao
                .AnyAsync(l => l.Id == dto.LinhaProducaoId);

            if (!linhaExiste)
                return BadRequest("A linha de produção informada não existe.");

            var historico = new HistoricoProducao
            {
                LinhaProducaoId = dto.LinhaProducaoId,
                QuantidadeProduzida = dto.QuantidadeProduzida,
                QuantidadeDefeituosa = dto.QuantidadeDefeituosa,
                TempoProducaoMinutos = dto.TempoProducaoMinutos,
                DataRegistro = dto.DataRegistro ?? DateTime.Now,
                Observacoes = dto.Observacoes
            };

            _context.HistoricosProducao.Add(historico);
            await _context.SaveChangesAsync();

            var historicoSalvo = await _context.HistoricosProducao
                .Include(h => h.LinhaProducao)
                .FirstAsync(h => h.Id == historico.Id);

            return CreatedAtAction(
                nameof(GetHistorico),
                new { id = historico.Id },
                MapearHistorico(historicoSalvo)
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> ExcluirHistorico(int id)
        {
            var historico = await _context.HistoricosProducao.FindAsync(id);

            if (historico == null)
                return NotFound();

            _context.HistoricosProducao.Remove(historico);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
