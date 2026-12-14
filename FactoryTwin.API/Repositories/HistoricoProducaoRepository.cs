
using FactoryTwin.API.Data;
using FactoryTwin.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Repositories
{
    public class HistoricoProducaoRepository
    {
        private readonly FactoryTwinContext _context;

        public HistoricoProducaoRepository(FactoryTwinContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<HistoricoProducao>> ObterTodosAsync()
        {
            return await _context.HistoricosProducao
                .Include(h => h.LinhaProducao)
                .ToListAsync();
        }

        public async Task<HistoricoProducao?> ObterPorIdAsync(int id)
        {
            return await _context.HistoricosProducao
                .Include(h => h.LinhaProducao)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<IEnumerable<HistoricoProducao>> ObterPorLinhaAsync(int linhaProducaoId)
        {
            return await _context.HistoricosProducao
                .Where(h => h.LinhaProducaoId == linhaProducaoId)
                .ToListAsync();
        }

        public async Task AdicionarAsync(HistoricoProducao historico)
        {
            await _context.HistoricosProducao.AddAsync(historico);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(HistoricoProducao historico)
        {
            _context.HistoricosProducao.Update(historico);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var historico = await _context.HistoricosProducao
                .FirstOrDefaultAsync(h => h.Id == id);

            if (historico != null)
            {
                _context.HistoricosProducao.Remove(historico);
                await _context.SaveChangesAsync();
            }
        }
    }
}
