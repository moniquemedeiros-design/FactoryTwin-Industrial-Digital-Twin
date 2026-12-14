
using FactoryTwin.API.Data;
using FactoryTwin.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Repositories
{
    public class SimulacaoRepository
    {
        private readonly FactoryTwinContext _context;

        public SimulacaoRepository(FactoryTwinContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Simulacao>> ObterTodasAsync()
        {
            return await _context.Simulacoes
                .Include(s => s.LinhaProducao)
                .Include(s => s.Resultados)
                .ToListAsync();
        }

        public async Task<Simulacao?> ObterPorIdAsync(int id)
        {
            return await _context.Simulacoes
                .Include(s => s.LinhaProducao)
                .Include(s => s.Resultados)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Simulacao>> ObterPorLinhaAsync(int linhaProducaoId)
        {
            return await _context.Simulacoes
                .Where(s => s.LinhaProducaoId == linhaProducaoId)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Simulacao simulacao)
        {
            await _context.Simulacoes.AddAsync(simulacao);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Simulacao simulacao)
        {
            _context.Simulacoes.Update(simulacao);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var simulacao = await _context.Simulacoes
                .FirstOrDefaultAsync(s => s.Id == id);

            if (simulacao != null)
            {
                _context.Simulacoes.Remove(simulacao);
                await _context.SaveChangesAsync();
            }
        }
    }
}
