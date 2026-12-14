
using FactoryTwin.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FactoryTwin.API.Data
{
    public class FactoryTwinContext : DbContext
    {
        public FactoryTwinContext(DbContextOptions<FactoryTwinContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<LinhaProducao> LinhasProducao { get; set; }
        public DbSet<Estacao> Estacoes { get; set; }
        public DbSet<Maquina> Maquinas { get; set; }
        public DbSet<Simulacao> Simulacoes { get; set; }
        public DbSet<Resultado> Resultados { get; set; }
        public DbSet<ParametrosProducao> ParametrosProducao { get; set; }
        public DbSet<HistoricoProducao> HistoricosProducao { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // USUÁRIOS
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // LINHA DE PRODUÇÃO -> ESTAÇÕES
            modelBuilder.Entity<Estacao>()
                .HasOne(e => e.LinhaProducao)
                .WithMany(l => l.Estacoes)
                .HasForeignKey(e => e.LinhaProducaoId)
                .OnDelete(DeleteBehavior.Restrict);

            // ESTAÇÃO -> MÁQUINAS
            modelBuilder.Entity<Maquina>()
                .HasOne(m => m.Estacao)
                .WithMany(e => e.Maquinas)
                .HasForeignKey(m => m.EstacaoId)
                .OnDelete(DeleteBehavior.Restrict);

            // LINHA DE PRODUÇÃO -> SIMULAÇÕES
            modelBuilder.Entity<Simulacao>()
                .HasOne(s => s.LinhaProducao)
                .WithMany(l => l.Simulacoes)
                .HasForeignKey(s => s.LinhaProducaoId)
                .OnDelete(DeleteBehavior.Restrict);

            // SIMULAÇÃO -> RESULTADOS
            modelBuilder.Entity<Resultado>()
                .HasOne(r => r.Simulacao)
                .WithMany(s => s.Resultados)
                .HasForeignKey(r => r.SimulacaoId)
                .OnDelete(DeleteBehavior.Cascade);

            // LINHA DE PRODUÇÃO -> PARÂMETROS
            modelBuilder.Entity<ParametrosProducao>()
                .HasOne(p => p.LinhaProducao)
                .WithOne(l => l.ParametrosProducao)
                .HasForeignKey<ParametrosProducao>(p => p.LinhaProducaoId)
                .OnDelete(DeleteBehavior.Restrict);

            // LINHA DE PRODUÇÃO -> HISTÓRICO
            modelBuilder.Entity<HistoricoProducao>()
                .HasOne(h => h.LinhaProducao)
                .WithMany(l => l.HistoricosProducao)
                .HasForeignKey(h => h.LinhaProducaoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
