
using FactoryTwin.API.Data;
using FactoryTwin.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Repositories
{
    public class ResultadoRepository
    {
        private readonly FactoryTwinContext _context;

        public ResultadoRepository(FactoryTwinContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Resultado>> ObterTodosAsync()
        {
            return await _context.Resultados
                .Include(r => r.Simulacao)
                .ToListAsync();
        }

        public async Task<Resultado?> ObterPorIdAsync(int id)
        {
            return await _context.Resultados
                .Include(r => r.Simulacao)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Resultado>> ObterPorSimulacaoAsync(int simulacaoId)
        {
            return await _context.Resultados
                .Where(r => r.SimulacaoId == simulacaoId)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Resultado resultado)
        {
            await _context.Resultados.AddAsync(resultado);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Resultado resultado)
        {
            _context.Resultados.Update(resultado);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var resultado = await _context.Resultados
                .FirstOrDefaultAsync(r => r.Id == id);

            if (resultado != null)
            {
                _context.Resultados.Remove(resultado);
                await _context.SaveChangesAsync();
            }
        }
    }
}
