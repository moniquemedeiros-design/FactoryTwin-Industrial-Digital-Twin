
using FactoryTwin.API.DTOs.Simulacao;
using FactoryTwin.API.Models;
using FactoryTwin.API.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Services
{
    public class SimulacaoService
    {
        private readonly SimulacaoRepository _repository;

        public SimulacaoService(SimulacaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SimulacaoDTO>> ObterTodasAsync()
        {
            var simulacoes = await _repository.ObterTodasAsync();

            return simulacoes.Select(s => new SimulacaoDTO
            {
                Id = s.Id,
                Nome = s.Nome,
                LinhaProducaoId = s.LinhaProducaoId,
                DataExecucao = s.DataExecucao,
                Status = s.Status,
                QuantidadeProduzida = s.QuantidadeProduzida,
                DuracaoMinutos = s.DuracaoMinutos,
                Observacoes = s.Observacoes
            });
        }

        public async Task<SimulacaoDTO?> ObterPorIdAsync(int id)
        {
            var simulacao = await _repository.ObterPorIdAsync(id);

            if (simulacao == null)
                return null;

            return new SimulacaoDTO
            {
                Id = simulacao.Id,
                Nome = simulacao.Nome,
                LinhaProducaoId = simulacao.LinhaProducaoId,
                DataExecucao = simulacao.DataExecucao,
                Status = simulacao.Status,
                QuantidadeProduzida = simulacao.QuantidadeProduzida,
                DuracaoMinutos = simulacao.DuracaoMinutos,
                Observacoes = simulacao.Observacoes
            };
        }

        public async Task AdicionarAsync(SimulacaoDTO dto)
        {
            var simulacao = new Simulacao
            {
                Nome = dto.Nome,
                LinhaProducaoId = dto.LinhaProducaoId,
                DataExecucao = dto.DataExecucao == default
                    ? System.DateTime.Now
                    : dto.DataExecucao,
                Status = dto.Status,
                QuantidadeProduzida = dto.QuantidadeProduzida,
                DuracaoMinutos = dto.DuracaoMinutos,
                Observacoes = dto.Observacoes
            };

            await _repository.AdicionarAsync(simulacao);
        }

        public async Task AtualizarAsync(int id, SimulacaoDTO dto)
        {
            var simulacao = await _repository.ObterPorIdAsync(id);

            if (simulacao == null)
                throw new System.Exception("Simulação não encontrada.");

            simulacao.Nome = dto.Nome;
            simulacao.LinhaProducaoId = dto.LinhaProducaoId;
            simulacao.DataExecucao = dto.DataExecucao;
            simulacao.Status = dto.Status;
            simulacao.QuantidadeProduzida = dto.QuantidadeProduzida;
            simulacao.DuracaoMinutos = dto.DuracaoMinutos;
            simulacao.Observacoes = dto.Observacoes;

            await _repository.AtualizarAsync(simulacao);
        }

        public async Task RemoverAsync(int id)
        {
            await _repository.RemoverAsync(id);
        }
    }
}
