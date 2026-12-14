
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FactoryTwin.API.Models
{
    public class HistoricoProducao
    {
        public int Id { get; set; }

        [Required]
        public int LinhaProducaoId { get; set; }

        [ForeignKey(nameof(LinhaProducaoId))]
        public LinhaProducao? LinhaProducao { get; set; }

        [Range(0, 1000000)]
        public int QuantidadeProduzida { get; set; }

        [Range(0, 1000000)]
        public int QuantidadeDefeituosa { get; set; }

        [Range(0, 100000)]
        public double TempoProducaoMinutos { get; set; }

        public DateTime DataRegistro { get; set; } = DateTime.Now;

        [StringLength(300)]
        public string? Observacoes { get; set; }
    }
}
