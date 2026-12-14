
using FactoryTwin.API.Data;
using FactoryTwin.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FactoryTwin.API.Repositories
{
    public class MaquinaRepository
    {
        private readonly FactoryTwinContext _context;

        public MaquinaRepository(FactoryTwinContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Maquina>> ObterTodasAsync()
        {
            return await _context.Maquinas
                .Include(m => m.Estacao)
                .ThenInclude(e => e!.LinhaProducao)
                .ToListAsync();
        }

        public async Task<Maquina?> ObterPorIdAsync(int id)
        {
            return await _context.Maquinas
                .Include(m => m.Estacao)
                .ThenInclude(e => e!.LinhaProducao)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Maquina>> ObterPorEstacaoAsync(int estacaoId)
        {
            return await _context.Maquinas
                .Where(m => m.EstacaoId == estacaoId)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Maquina maquina)
        {
            await _context.Maquinas.AddAsync(maquina);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Maquina maquina)
        {
            _context.Maquinas.Update(maquina);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var maquina = await _context.Maquinas
                .FirstOrDefaultAsync(m => m.Id == id);

            if (maquina != null)
            {
                _context.Maquinas.Remove(maquina);
                await _context.SaveChangesAsync();
            }
        }
    }
}
