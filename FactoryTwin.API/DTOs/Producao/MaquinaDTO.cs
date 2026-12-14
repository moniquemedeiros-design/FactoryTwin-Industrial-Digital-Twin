
using System;
using System.ComponentModel.DataAnnotations;

namespace FactoryTwin.API.DTOs.Producao
{
    public class MaquinaDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Modelo { get; set; }

        [StringLength(100)]
        public string? Fabricante { get; set; }

        [Required]
        [StringLength(100)]
        public string Status { get; set; } = "Operacional";

        [Required]
        public int EstacaoId { get; set; }

        public DateTime DataCadastro { get; set; }
    }
}
