
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FactoryTwin.API.Models
{
    public class Resultado
    {
        public int Id { get; set; }

        [Required]
        public int SimulacaoId { get; set; }

        [ForeignKey(nameof(SimulacaoId))]
        public Simulacao? Simulacao { get; set; }

        [Range(0, 1000000)]
        public double Produtividade { get; set; }

        [Range(0, 1000000)]
        public double Eficiencia { get; set; }

        [Range(0, 100000)]
        public double TempoMedioProducao { get; set; }

        [Range(0, 1000000)]
        public int TotalProduzido { get; set; }

        public DateTime DataRegistro { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Observacoes { get; set; }
    }
}
