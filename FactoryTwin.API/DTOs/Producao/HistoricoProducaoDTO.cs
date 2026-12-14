
using System;
using System.ComponentModel.DataAnnotations;

namespace FactoryTwin.API.DTOs.Producao
{
    public class HistoricoProducaoDTO
    {
        public int Id { get; set; }

        [Required]
        public int LinhaProducaoId { get; set; }

        [Range(0, 1000000)]
        public int QuantidadeProduzida { get; set; }

        [Range(0, 1000000)]
        public int QuantidadeDefeituosa { get; set; }

        [Range(0, 100000)]
        public double TempoProducaoMinutos { get; set; }

        public DateTime DataRegistro { get; set; }

        [StringLength(300)]
        public string? Observacoes { get; set; }
    }
}
