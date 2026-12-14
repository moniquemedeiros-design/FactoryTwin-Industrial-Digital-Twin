
using FactoryTwin.API.DTOs.Producao;
using FactoryTwin.API.Models;
using FactoryTwin.API.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Services
{
    public class HistoricoProducaoService
    {
        private readonly HistoricoProducaoRepository _repository;

        public HistoricoProducaoService(
            HistoricoProducaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<HistoricoProducaoDTO>> ObterTodosAsync()
        {
            var historicos = await _repository.ObterTodosAsync();

            return historicos.Select(h => new HistoricoProducaoDTO
            {
                Id = h.Id,
                LinhaProducaoId = h.LinhaProducaoId,
                QuantidadeProduzida = h.QuantidadeProduzida,
                QuantidadeDefeituosa = h.QuantidadeDefeituosa,
                TempoProducaoMinutos = h.TempoProducaoMinutos,
                DataRegistro = h.DataRegistro,
                Observacoes = h.Observacoes
            });
        }

        public async Task<HistoricoProducaoDTO?> ObterPorIdAsync(int id)
        {
            var historico = await _repository.ObterPorIdAsync(id);

            if (historico == null)
                return null;

            return new HistoricoProducaoDTO
            {
                Id = historico.Id,
                LinhaProducaoId = historico.LinhaProducaoId,
                QuantidadeProduzida = historico.QuantidadeProduzida,
                QuantidadeDefeituosa = historico.QuantidadeDefeituosa,
                TempoProducaoMinutos = historico.TempoProducaoMinutos,
                DataRegistro = historico.DataRegistro,
                Observacoes = historico.Observacoes
            };
        }

        public async Task AdicionarAsync(HistoricoProducaoDTO dto)
        {
            var historico = new HistoricoProducao
            {
                LinhaProducaoId = dto.LinhaProducaoId,
                QuantidadeProduzida = dto.QuantidadeProduzida,
                QuantidadeDefeituosa = dto.QuantidadeDefeituosa,
                TempoProducaoMinutos = dto.TempoProducaoMinutos,
                Observacoes = dto.Observacoes
            };

            await _repository.AdicionarAsync(historico);
        }

        public async Task AtualizarAsync(
            int id,
            HistoricoProducaoDTO dto)
        {
            var historico = await _repository.ObterPorIdAsync(id);

            if (historico == null)
                throw new System.Exception(
                    "Histórico de produção não encontrado.");

            historico.LinhaProducaoId = dto.LinhaProducaoId;
            historico.QuantidadeProduzida = dto.QuantidadeProduzida;
            historico.QuantidadeDefeituosa = dto.QuantidadeDefeituosa;
            historico.TempoProducaoMinutos = dto.TempoProducaoMinutos;
            historico.Observacoes = dto.Observacoes;

            await _repository.AtualizarAsync(historico);
        }

        public async Task RemoverAsync(int id)
        {
            await _repository.RemoverAsync(id);
        }
    }
}
