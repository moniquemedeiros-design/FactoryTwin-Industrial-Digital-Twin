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
    public class SimulacoesController : ControllerBase
    {
        private readonly FactoryTwinContext _context;

        public SimulacoesController(FactoryTwinContext context)
        {
            _context = context;
        }

        private static SimulacaoDTO MapearSimulacao(Simulacao simulacao)
        {
            return new SimulacaoDTO
            {
                Id = simulacao.Id,
                Nome = simulacao.Nome,
                LinhaProducaoId = simulacao.LinhaProducaoId,
                NomeLinhaProducao = simulacao.LinhaProducao?.Nome,
                DataExecucao = simulacao.DataExecucao,
                Status = simulacao.Status,
                QuantidadeProduzida = simulacao.QuantidadeProduzida,
                DuracaoMinutos = simulacao.DuracaoMinutos,
                Observacoes = simulacao.Observacoes,
                ResultadosIds = simulacao.Resultados
                    .Select(r => r.Id)
                    .ToList()
            };
        }

        // GET: api/Simulacoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SimulacaoDTO>>> GetSimulacoes()
        {
            var simulacoes = await _context.Simulacoes
                .Include(s => s.LinhaProducao)
                .Include(s => s.Resultados)
                .AsNoTracking()
                .ToListAsync();

            return simulacoes.Select(MapearSimulacao).ToList();
        }

        // GET: api/Simulacoes/1
        [HttpGet("{id}")]
        public async Task<ActionResult<SimulacaoDTO>> GetSimulacao(int id)
        {
            var simulacao = await _context.Simulacoes
                .Include(s => s.LinhaProducao)
                .Include(s => s.Resultados)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (simulacao == null)
                return NotFound();

            return MapearSimulacao(simulacao);
        }

        // POST: api/Simulacoes
        [HttpPost]
        public async Task<ActionResult<SimulacaoDTO>> CriarSimulacao(
            CriarSimulacaoDTO dto)
        {
            if (dto.QuantidadeProduzida <= 0 || dto.DuracaoMinutos <= 0)
                return BadRequest("Quantidade produzida e duração devem ser maiores que zero.");

            var linhaExiste = await _context.LinhasProducao
                .AnyAsync(l => l.Id == dto.LinhaProducaoId);

            if (!linhaExiste)
                return BadRequest("A linha de produção informada não existe.");

            var parametros = await _context.ParametrosProducao
                .FirstOrDefaultAsync(p => p.LinhaProducaoId == dto.LinhaProducaoId);

            if (parametros == null)
                return BadRequest("Cadastre os parâmetros de produção da linha antes de criar uma simulação.");

            if (parametros.TempoDisponivelMinutos <= 0 ||
                parametros.Disponibilidade <= 0 ||
                parametros.MetaProducao <= 0 ||
                parametros.TaxaDefeitos < 0 ||
                parametros.TaxaDefeitos >= 100 ||
                parametros.Disponibilidade > 100)
            {
                return BadRequest("Os parâmetros de produção possuem valores inválidos.");
            }

            var simulacao = new Simulacao
            {
                Nome = dto.Nome,
                LinhaProducaoId = dto.LinhaProducaoId,
                DataExecucao = dto.DataExecucao ?? DateTime.Now,
                Status = dto.Status,
                QuantidadeProduzida = dto.QuantidadeProduzida,
                DuracaoMinutos = dto.DuracaoMinutos,
                Observacoes = dto.Observacoes
            };

            simulacao.Resultados.Add(CalcularResultado(simulacao, parametros));

            _context.Simulacoes.Add(simulacao);
            await _context.SaveChangesAsync();

            var criada = await _context.Simulacoes
                .Include(s => s.LinhaProducao)
                .Include(s => s.Resultados)
                .AsNoTracking()
                .FirstAsync(s => s.Id == simulacao.Id);

            return CreatedAtAction(
                nameof(GetSimulacao),
                new { id = criada.Id },
                MapearSimulacao(criada));
        }

        // PUT: api/Simulacoes/1
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarSimulacao(
            int id, CriarSimulacaoDTO dto)
        {
            if (dto.QuantidadeProduzida <= 0 || dto.DuracaoMinutos <= 0)
                return BadRequest("Quantidade produzida e duração devem ser maiores que zero.");

            var existente = await _context.Simulacoes
                .Include(s => s.Resultados)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (existente == null)
                return NotFound();

            var linhaExiste = await _context.LinhasProducao
                .AnyAsync(l => l.Id == dto.LinhaProducaoId);

            if (!linhaExiste)
                return BadRequest("A linha de produção informada não existe.");

            var parametros = await _context.ParametrosProducao
                .FirstOrDefaultAsync(p => p.LinhaProducaoId == dto.LinhaProducaoId);

            if (parametros == null)
                return BadRequest("Cadastre os parâmetros de produção da linha antes de atualizar a simulação.");

            if (parametros.TempoDisponivelMinutos <= 0 ||
                parametros.Disponibilidade <= 0 ||
                parametros.MetaProducao <= 0 ||
                parametros.TaxaDefeitos < 0 ||
                parametros.TaxaDefeitos >= 100 ||
                parametros.Disponibilidade > 100)
            {
                return BadRequest("Os parâmetros de produção possuem valores inválidos.");
            }

            existente.Nome = dto.Nome;
            existente.LinhaProducaoId = dto.LinhaProducaoId;
            existente.DataExecucao = dto.DataExecucao ?? DateTime.Now;
            existente.Status = dto.Status;
            existente.QuantidadeProduzida = dto.QuantidadeProduzida;
            existente.DuracaoMinutos = dto.DuracaoMinutos;
            existente.Observacoes = dto.Observacoes;

            var novoResultado = CalcularResultado(existente, parametros);

            if (existente.Resultados.Any())
            {
                var resultadoExistente = existente.Resultados.First();

                resultadoExistente.Produtividade = novoResultado.Produtividade;
                resultadoExistente.Eficiencia = novoResultado.Eficiencia;
                resultadoExistente.TempoMedioProducao = novoResultado.TempoMedioProducao;
                resultadoExistente.TotalProduzido = novoResultado.TotalProduzido;
                resultadoExistente.DataRegistro = DateTime.Now;
                resultadoExistente.Observacoes = novoResultado.Observacoes;

                _context.Resultados.RemoveRange(existente.Resultados.Skip(1).ToList());
            }
            else
            {
                existente.Resultados.Add(novoResultado);
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Simulacoes/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> ExcluirSimulacao(int id)
        {
            var simulacao = await _context.Simulacoes.FindAsync(id);

            if (simulacao == null)
                return NotFound();

            _context.Simulacoes.Remove(simulacao);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static Resultado CalcularResultado(
            Simulacao simulacao,
            ParametrosProducao parametros)
        {
            var produtividade =
                (double)simulacao.QuantidadeProduzida / simulacao.DuracaoMinutos * 60;

            var tempoMedio =
                simulacao.DuracaoMinutos / simulacao.QuantidadeProduzida;

            var producaoAprovada =
                simulacao.QuantidadeProduzida *
                (1 - parametros.TaxaDefeitos / 100);

            var metaProporcional =
                parametros.MetaProducao *
                (simulacao.DuracaoMinutos / parametros.TempoDisponivelMinutos);

            var metaAjustada =
                metaProporcional * (parametros.Disponibilidade / 100);

            var eficiencia =
                metaAjustada > 0
                    ? (producaoAprovada / metaAjustada) * 100
                    : 0;

            return new Resultado
            {
                Produtividade = produtividade,
                Eficiencia = eficiencia,
                TempoMedioProducao = tempoMedio,
                TotalProduzido = simulacao.QuantidadeProduzida,
                DataRegistro = DateTime.Now,
                Observacoes =
                    "Indicadores estimados matematicamente com base na quantidade produzida, " +
                    "duração da simulação e parâmetros cadastrados para a linha de produção. " +
                    "A eficiência representa o atingimento estimado da meta, considerando " +
                    "taxa de defeitos e disponibilidade."
            };
        }
    }
}
