
using FactoryTwin.API.DTOs.Producao;
using FactoryTwin.API.Models;
using FactoryTwin.API.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Services
{
    public class EstacaoService
    {
        private readonly EstacaoRepository _repository;

        public EstacaoService(EstacaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<EstacaoDTO>> ObterTodasAsync()
        {
            var estacoes = await _repository.ObterTodasAsync();

            return estacoes.Select(e => new EstacaoDTO
            {
                Id = e.Id,
                Nome = e.Nome,
                LinhaProducaoId = e.LinhaProducaoId
            });
        }

        public async Task<EstacaoDTO?> ObterPorIdAsync(int id)
        {
            var estacao = await _repository.ObterPorIdAsync(id);

            if (estacao == null)
                return null;

            return new EstacaoDTO
            {
                Id = estacao.Id,
                Nome = estacao.Nome,
                LinhaProducaoId = estacao.LinhaProducaoId
            };
        }

        public async Task AdicionarAsync(EstacaoDTO dto)
        {
            var estacao = new Estacao
            {
                Nome = dto.Nome,
                LinhaProducaoId = dto.LinhaProducaoId
            };

            await _repository.AdicionarAsync(estacao);
        }

        public async Task AtualizarAsync(int id, EstacaoDTO dto)
        {
            var estacao = await _repository.ObterPorIdAsync(id);

            if (estacao == null)
                throw new System.Exception("Estação não encontrada.");

            estacao.Nome = dto.Nome;
            estacao.LinhaProducaoId = dto.LinhaProducaoId;

            await _repository.AtualizarAsync(estacao);
        }

        public async Task RemoverAsync(int id)
        {
            await _repository.RemoverAsync(id);
        }
    }
}
