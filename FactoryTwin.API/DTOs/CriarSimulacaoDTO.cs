using System.ComponentModel.DataAnnotations;

namespace FactoryTwin.API.DTOs
{
    public class CriarSimulacaoDTO
    {
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public int LinhaProducaoId { get; set; }

        public DateTime? DataExecucao { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pendente";

        [Range(1, 1000000)]
        public int QuantidadeProduzida { get; set; }

        [Range(0.01, 100000)]
        public double DuracaoMinutos { get; set; }

        [StringLength(1000)]
        public string? Observacoes { get; set; }
    }
}
