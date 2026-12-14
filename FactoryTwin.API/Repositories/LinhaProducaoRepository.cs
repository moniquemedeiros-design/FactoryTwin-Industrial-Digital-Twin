
using FactoryTwin.API.Data;
using FactoryTwin.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FactoryTwin.API.Repositories
{
    public class LinhaProducaoRepository
    {
        private readonly FactoryTwinContext _context;

        public LinhaProducaoRepository(FactoryTwinContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LinhaProducao>> ObterTodasAsync()
        {
            return await _context.LinhasProducao
                .Include(l => l.Estacoes)
                .Include(l => l.ParametrosProducao)
                .ToListAsync();
        }

        public async Task<LinhaProducao?> ObterPorIdAsync(int id)
        {
            return await _context.LinhasProducao
                .Include(l => l.Estacoes)
                .Include(l => l.ParametrosProducao)
                .Include(l => l.Simulacoes)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task AdicionarAsync(LinhaProducao linha)
        {
            await _context.LinhasProducao.AddAsync(linha);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(LinhaProducao linha)
        {
            _context.LinhasProducao.Update(linha);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var linha = await _context.LinhasProducao
                .FirstOrDefaultAsync(l => l.Id == id);

            if (linha != null)
            {
                _context.LinhasProducao.Remove(linha);
                await _context.SaveChangesAsync();
            }
        }
    }
}
