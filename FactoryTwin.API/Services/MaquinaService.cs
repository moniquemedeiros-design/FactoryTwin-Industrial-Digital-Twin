
using FactoryTwin.API.DTOs.Producao;
using FactoryTwin.API.Models;
using FactoryTwin.API.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Services
{
    public class MaquinaService
    {
        private readonly MaquinaRepository _repository;

        public MaquinaService(MaquinaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<MaquinaDTO>> ObterTodasAsync()
        {
            var maquinas = await _repository.ObterTodasAsync();

            return maquinas.Select(m => new MaquinaDTO
            {
                Id = m.Id,
                Nome = m.Nome,
                Modelo = m.Modelo,
                EstacaoId = m.EstacaoId
            });
        }

        public async Task<MaquinaDTO?> ObterPorIdAsync(int id)
        {
            var maquina = await _repository.ObterPorIdAsync(id);

            if (maquina == null)
                return null;

            return new MaquinaDTO
            {
                Id = maquina.Id,
                Nome = maquina.Nome,
                Modelo = maquina.Modelo,
                EstacaoId = maquina.EstacaoId
            };
        }

        public async Task AdicionarAsync(MaquinaDTO dto)
        {
            var maquina = new Maquina
            {
                Nome = dto.Nome,
                Modelo = dto.Modelo,
                EstacaoId = dto.EstacaoId
            };

            await _repository.AdicionarAsync(maquina);
        }

        public async Task AtualizarAsync(int id, MaquinaDTO dto)
        {
            var maquina = await _repository.ObterPorIdAsync(id);

            if (maquina == null)
                throw new System.Exception("Máquina não encontrada.");

            maquina.Nome = dto.Nome;
            maquina.Modelo = dto.Modelo;
            maquina.EstacaoId = dto.EstacaoId;

            await _repository.AtualizarAsync(maquina);
        }

        public async Task RemoverAsync(int id)
        {
            await _repository.RemoverAsync(id);
        }
    }
}
