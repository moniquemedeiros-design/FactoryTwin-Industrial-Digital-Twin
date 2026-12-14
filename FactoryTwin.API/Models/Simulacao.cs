
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FactoryTwin.API.Models
{
    public class Simulacao
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public int LinhaProducaoId { get; set; }

        [ForeignKey(nameof(LinhaProducaoId))]
        public LinhaProducao? LinhaProducao { get; set; }

        public DateTime DataExecucao { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pendente";

        [Range(0, 1000000)]
        public int QuantidadeProduzida { get; set; }

        [Range(0, 100000)]
        public double DuracaoMinutos { get; set; }

        [StringLength(1000)]
        public string? Observacoes { get; set; }

        public ICollection<Resultado> Resultados { get; set; } = new List<Resultado>();
    }
}
