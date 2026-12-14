using FactoryTwin.API.Data;
using FactoryTwin.API.Models;
using FactoryTwin.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryTwin.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MaquinasController : ControllerBase
    {
        private readonly FactoryTwinContext _context;

        public MaquinasController(FactoryTwinContext context)
        {
            _context = context;
        }

        private static MaquinaDTO MapearMaquina(Maquina maquina)
        {
            return new MaquinaDTO
            {
                Id = maquina.Id,
                Nome = maquina.Nome,
                Modelo = maquina.Modelo,
                Fabricante = maquina.Fabricante,
                Status = maquina.Status,
                EstacaoId = maquina.EstacaoId,
                NomeEstacao = maquina.Estacao?.Nome,
                DataCadastro = maquina.DataCadastro
            };
        }

        // GET: api/Maquinas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaquinaDTO>>> GetMaquinas()
        {
            var maquinas = await _context.Maquinas
                .Include(m => m.Estacao)
                .Select(m => new MaquinaDTO
                {
                    Id = m.Id,
                    Nome = m.Nome,
                    Modelo = m.Modelo,
                    Fabricante = m.Fabricante,
                    Status = m.Status,
                    EstacaoId = m.EstacaoId,
                    NomeEstacao = m.Estacao != null ? m.Estacao.Nome : null,
                    DataCadastro = m.DataCadastro
                })
                .ToListAsync();

            return Ok(maquinas);
        }

        // GET: api/Maquinas/1
        [HttpGet("{id}")]
        public async Task<ActionResult<MaquinaDTO>> GetMaquina(int id)
        {
            var maquina = await _context.Maquinas
                .Where(m => m.Id == id)
                .Select(m => new MaquinaDTO
                {
                    Id = m.Id,
                    Nome = m.Nome,
                    Modelo = m.Modelo,
                    Fabricante = m.Fabricante,
                    Status = m.Status,
                    EstacaoId = m.EstacaoId,
                    NomeEstacao = m.Estacao != null ? m.Estacao.Nome : null,
                    DataCadastro = m.DataCadastro
                })
                .FirstOrDefaultAsync();

            if (maquina == null)
                return NotFound();

            return Ok(maquina);
        }

        // POST: api/Maquinas
        [HttpPost]
        public async Task<ActionResult<MaquinaDTO>> CriarMaquina(Maquina maquina)
        {
            var estacaoExiste = await _context.Estacoes
                .AnyAsync(e => e.Id == maquina.EstacaoId);

            if (!estacaoExiste)
                return BadRequest("A estação informada não existe.");

            maquina.Estacao = null;

            _context.Maquinas.Add(maquina);
            await _context.SaveChangesAsync();

            var maquinaCriada = await _context.Maquinas
                .Include(m => m.Estacao)
                .FirstAsync(m => m.Id == maquina.Id);

            return CreatedAtAction(
                nameof(GetMaquina),
                new { id = maquina.Id },
                MapearMaquina(maquinaCriada)
            );
        }

        // PUT: api/Maquinas/1
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarMaquina(int id, Maquina maquina)
        {
            if (id != maquina.Id)
                return BadRequest();

            var estacaoExiste = await _context.Estacoes
                .AnyAsync(e => e.Id == maquina.EstacaoId);

            if (!estacaoExiste)
                return BadRequest("A estação informada não existe.");

            var maquinaExistente = await _context.Maquinas.FindAsync(id);

            if (maquinaExistente == null)
                return NotFound();

            maquinaExistente.Nome = maquina.Nome;
            maquinaExistente.Modelo = maquina.Modelo;
            maquinaExistente.Fabricante = maquina.Fabricante;
            maquinaExistente.Status = maquina.Status;
            maquinaExistente.EstacaoId = maquina.EstacaoId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Maquinas/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> ExcluirMaquina(int id)
        {
            var maquina = await _context.Maquinas.FindAsync(id);

            if (maquina == null)
                return NotFound();

            _context.Maquinas.Remove(maquina);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

