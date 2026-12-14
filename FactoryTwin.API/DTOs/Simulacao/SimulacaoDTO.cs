
using System;
using System.ComponentModel.DataAnnotations;

namespace FactoryTwin.API.DTOs.Simulacao
{
    public class SimulacaoDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public int LinhaProducaoId { get; set; }

        public DateTime DataExecucao { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pendente";

        [Range(0, 1000000)]
        public int QuantidadeProduzida { get; set; }

        [Range(0, 100000)]
        public double DuracaoMinutos { get; set; }

        [StringLength(1000)]
        public string? Observacoes { get; set; }
    }
}
