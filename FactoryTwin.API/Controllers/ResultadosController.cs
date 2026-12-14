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
    public class ResultadosController : ControllerBase
    {
        private readonly FactoryTwinContext _context;

        public ResultadosController(FactoryTwinContext context)
        {
            _context = context;
        }

        private static ResultadoDTO MapearResultado(Resultado resultado)
        {
            return new ResultadoDTO
            {
                Id = resultado.Id,
                SimulacaoId = resultado.SimulacaoId,
                NomeSimulacao = resultado.Simulacao?.Nome,
                Produtividade = resultado.Produtividade,
                Eficiencia = resultado.Eficiencia,
                TempoMedioProducao = resultado.TempoMedioProducao,
                TotalProduzido = resultado.TotalProduzido,
                DataRegistro = resultado.DataRegistro,
                Observacoes = resultado.Observacoes
            };
        }

        // GET: api/Resultados
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResultadoDTO>>> GetResultados()
        {
            var resultados = await _context.Resultados
                .Include(r => r.Simulacao)
                .ToListAsync();

            return resultados.Select(MapearResultado).ToList();
        }

        // GET: api/Resultados/1
        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoDTO>> GetResultado(int id)
        {
            var resultado = await _context.Resultados
                .Include(r => r.Simulacao)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (resultado == null)
                return NotFound();

            return MapearResultado(resultado);
        }

        // POST: api/Resultados
        [HttpPost]
        public async Task<ActionResult<ResultadoDTO>> CriarResultado(
            CriarResultadoDTO dto)
        {
            var simulacaoExiste = await _context.Simulacoes
                .AnyAsync(s => s.Id == dto.SimulacaoId);

            if (!simulacaoExiste)
                return BadRequest("A simulação informada não existe.");

            var resultado = new Resultado
            {
                SimulacaoId = dto.SimulacaoId,
                Produtividade = dto.Produtividade,
                Eficiencia = dto.Eficiencia,
                TempoMedioProducao = dto.TempoMedioProducao,
                TotalProduzido = dto.TotalProduzido,
                DataRegistro = dto.DataRegistro ?? DateTime.Now,
                Observacoes = dto.Observacoes
            };

            _context.Resultados.Add(resultado);
            await _context.SaveChangesAsync();

            var resultadoSalvo = await _context.Resultados
                .Include(r => r.Simulacao)
                .FirstAsync(r => r.Id == resultado.Id);

            return CreatedAtAction(
                nameof(GetResultado),
                new { id = resultado.Id },
                MapearResultado(resultadoSalvo)
            );
        }

        // DELETE: api/Resultados/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> ExcluirResultado(int id)
        {
            var resultado = await _context.Resultados.FindAsync(id);

            if (resultado == null)
                return NotFound();

            _context.Resultados.Remove(resultado);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
