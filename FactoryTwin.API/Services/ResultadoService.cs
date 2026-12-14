
using FactoryTwin.API.DTOs.Simulacao;
using FactoryTwin.API.Models;
using FactoryTwin.API.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Services
{
    public class ResultadoService
    {
        private readonly ResultadoRepository _repository;

        public ResultadoService(ResultadoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ResultadoDTO>> ObterTodosAsync()
        {
            var resultados = await _repository.ObterTodosAsync();

            return resultados.Select(r => new ResultadoDTO
            {
                Id = r.Id,
                SimulacaoId = r.SimulacaoId
            });
        }

        public async Task<ResultadoDTO?> ObterPorIdAsync(int id)
        {
            var resultado = await _repository.ObterPorIdAsync(id);

            if (resultado == null)
                return null;

            return new ResultadoDTO
            {
                Id = resultado.Id,
                SimulacaoId = resultado.SimulacaoId
            };
        }

        public async Task AdicionarAsync(ResultadoDTO dto)
        {
            var resultado = new Resultado
            {
                SimulacaoId = dto.SimulacaoId
            };

            await _repository.AdicionarAsync(resultado);
        }

        public async Task AtualizarAsync(int id, ResultadoDTO dto)
        {
            var resultado = await _repository.ObterPorIdAsync(id);

            if (resultado == null)
                throw new System.Exception("Resultado não encontrado.");

            resultado.SimulacaoId = dto.SimulacaoId;

            await _repository.AtualizarAsync(resultado);
        }

        public async Task RemoverAsync(int id)
        {
            await _repository.RemoverAsync(id);
        }
    }
}
