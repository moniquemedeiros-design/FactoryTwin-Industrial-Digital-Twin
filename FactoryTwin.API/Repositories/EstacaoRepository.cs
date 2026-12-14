
using FactoryTwin.API.Data;
using FactoryTwin.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FactoryTwin.API.Repositories
{
    public class EstacaoRepository
    {
        private readonly FactoryTwinContext _context;

        public EstacaoRepository(FactoryTwinContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Estacao>> ObterTodasAsync()
        {
            return await _context.Estacoes
                .Include(e => e.LinhaProducao)
                .Include(e => e.Maquinas)
                .ToListAsync();
        }

        public async Task<Estacao?> ObterPorIdAsync(int id)
        {
            return await _context.Estacoes
                .Include(e => e.LinhaProducao)
                .Include(e => e.Maquinas)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<Estacao>> ObterPorLinhaAsync(int linhaProducaoId)
        {
            return await _context.Estacoes
                .Include(e => e.Maquinas)
                .Where(e => e.LinhaProducaoId == linhaProducaoId)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Estacao estacao)
        {
            await _context.Estacoes.AddAsync(estacao);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Estacao estacao)
        {
            _context.Estacoes.Update(estacao);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var estacao = await _context.Estacoes
                .FirstOrDefaultAsync(e => e.Id == id);

            if (estacao != null)
            {
                _context.Estacoes.Remove(estacao);
                await _context.SaveChangesAsync();
            }
        }
    }
}
