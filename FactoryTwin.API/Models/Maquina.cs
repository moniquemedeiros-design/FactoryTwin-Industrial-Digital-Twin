
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FactoryTwin.API.Models
{
    public class Maquina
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
        public string Status { get; set; } = "Operacional";

        public int EstacaoId { get; set; }

        [ForeignKey(nameof(EstacaoId))]
        public Estacao? Estacao { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}
