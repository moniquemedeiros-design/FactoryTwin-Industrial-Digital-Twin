
using FactoryTwin.API.Data;
using FactoryTwin.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FactoryTwin.API.Repositories
{
    public class ParametrosProducaoRepository
    {
        private readonly FactoryTwinContext _context;

        public ParametrosProducaoRepository(FactoryTwinContext context)
        {
            _context = context;
        }

        public async Task<ParametrosProducao?> ObterPorIdAsync(int id)
        {
            return await _context.ParametrosProducao
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<ParametrosProducao?> ObterPorLinhaAsync(int linhaProducaoId)
        {
            return await _context.ParametrosProducao
                .FirstOrDefaultAsync(p => p.LinhaProducaoId == linhaProducaoId);
        }

        public async Task AdicionarAsync(ParametrosProducao parametros)
        {
            await _context.ParametrosProducao.AddAsync(parametros);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(ParametrosProducao parametros)
        {
            _context.ParametrosProducao.Update(parametros);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var parametros = await ObterPorIdAsync(id);

            if (parametros != null)
            {
                _context.ParametrosProducao.Remove(parametros);
                await _context.SaveChangesAsync();
            }
        }
    }
}
