
using FactoryTwin.API.DTOs.Producao;
using FactoryTwin.API.Interfaces;
using FactoryTwin.API.Models;
using FactoryTwin.API.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Services
{
    public class LinhaProducaoService
    {
        private readonly LinhaProducaoRepository _repository;

        public LinhaProducaoService(LinhaProducaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<LinhaProducaoDTO>> ObterTodasAsync()
        {
            var linhas = await _repository.ObterTodasAsync();

            return linhas.Select(l => new LinhaProducaoDTO
            {
                Id = l.Id,
                Nome = l.Nome
            });
        }

        public async Task<LinhaProducaoDTO?> ObterPorIdAsync(int id)
        {
            var linha = await _repository.ObterPorIdAsync(id);

            if (linha == null)
                return null;

            return new LinhaProducaoDTO
            {
                Id = linha.Id,
                Nome = linha.Nome
            };
        }

        public async Task AdicionarAsync(LinhaProducaoDTO dto)
        {
            var linha = new LinhaProducao
            {
                Nome = dto.Nome
            };

            await _repository.AdicionarAsync(linha);
        }

        public async Task AtualizarAsync(int id, LinhaProducaoDTO dto)
        {
            var linha = await _repository.ObterPorIdAsync(id);

            if (linha == null)
                throw new System.Exception("Linha de produção não encontrada.");

            linha.Nome = dto.Nome;

            await _repository.AtualizarAsync(linha);
        }

        public async Task RemoverAsync(int id)
        {
            await _repository.RemoverAsync(id);
        }
    }
}
