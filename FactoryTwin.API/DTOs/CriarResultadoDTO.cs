using System.ComponentModel.DataAnnotations;

namespace FactoryTwin.API.DTOs
{
    public class CriarResultadoDTO
    {
        [Required]
        public int SimulacaoId { get; set; }

        [Range(0, 1000000)]
        public double Produtividade { get; set; }

        [Range(0, 1000000)]
        public double Eficiencia { get; set; }

        [Range(0, 100000)]
        public double TempoMedioProducao { get; set; }

        [Range(0, 1000000)]
        public int TotalProduzido { get; set; }

        public DateTime? DataRegistro { get; set; }

        [StringLength(500)]
        public string? Observacoes { get; set; }
    }
}
