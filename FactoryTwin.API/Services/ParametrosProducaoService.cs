
using FactoryTwin.API.DTOs.Producao;
using FactoryTwin.API.Models;
using FactoryTwin.API.Repositories;
using System.Threading.Tasks;

namespace FactoryTwin.API.Services
{
    public class ParametrosProducaoService
    {
        private readonly ParametrosProducaoRepository _repository;

        public ParametrosProducaoService(
            ParametrosProducaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<ParametrosProducaoDTO?> ObterPorIdAsync(int id)
        {
            var parametros = await _repository.ObterPorIdAsync(id);

            if (parametros == null)
                return null;

            return new ParametrosProducaoDTO
            {
                Id = parametros.Id,
                LinhaProducaoId = parametros.LinhaProducaoId,
                MetaProducao = parametros.MetaProducao,
                TempoDisponivelMinutos = parametros.TempoDisponivelMinutos,
                TaxaDefeitos = parametros.TaxaDefeitos,
                Disponibilidade = parametros.Disponibilidade
            };
        }

        public async Task<ParametrosProducaoDTO?> ObterPorLinhaAsync(
            int linhaProducaoId)
        {
            var parametros = await _repository.ObterPorLinhaAsync(
                linhaProducaoId);

            if (parametros == null)
                return null;

            return new ParametrosProducaoDTO
            {
                Id = parametros.Id,
                LinhaProducaoId = parametros.LinhaProducaoId,
                MetaProducao = parametros.MetaProducao,
                TempoDisponivelMinutos = parametros.TempoDisponivelMinutos,
                TaxaDefeitos = parametros.TaxaDefeitos,
                Disponibilidade = parametros.Disponibilidade
            };
        }

        public async Task AdicionarAsync(ParametrosProducaoDTO dto)
        {
            var existente = await _repository.ObterPorLinhaAsync(
                dto.LinhaProducaoId);

            if (existente != null)
                throw new System.Exception(
                    "Esta linha já possui parâmetros cadastrados.");

            var parametros = new ParametrosProducao
            {
                LinhaProducaoId = dto.LinhaProducaoId,
                MetaProducao = dto.MetaProducao,
                TempoDisponivelMinutos = dto.TempoDisponivelMinutos,
                TaxaDefeitos = dto.TaxaDefeitos,
                Disponibilidade = dto.Disponibilidade
            };

            await _repository.AdicionarAsync(parametros);
        }

        public async Task AtualizarAsync(
            int id,
            ParametrosProducaoDTO dto)
        {
            var parametros = await _repository.ObterPorIdAsync(id);

            if (parametros == null)
                throw new System.Exception(
                    "Parâmetros de produção não encontrados.");

            parametros.LinhaProducaoId = dto.LinhaProducaoId;
            parametros.MetaProducao = dto.MetaProducao;
            parametros.TempoDisponivelMinutos = dto.TempoDisponivelMinutos;
            parametros.TaxaDefeitos = dto.TaxaDefeitos;
            parametros.Disponibilidade = dto.Disponibilidade;

            await _repository.AtualizarAsync(parametros);
        }

        public async Task RemoverAsync(int id)
        {
            await _repository.RemoverAsync(id);
        }
    }
}
