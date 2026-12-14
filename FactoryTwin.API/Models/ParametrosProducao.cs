
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FactoryTwin.API.Models
{
    public class ParametrosProducao
    {
        public int Id { get; set; }

        [Required]
        public int LinhaProducaoId { get; set; }

        [ForeignKey(nameof(LinhaProducaoId))]
        public LinhaProducao? LinhaProducao { get; set; }

        [Range(1, 100000)]
        public int MetaProducao { get; set; }

        [Range(1, 1440)]
        public int TempoDisponivelMinutos { get; set; }

        [Range(0, 100)]
        public double TaxaDefeitos { get; set; }

        [Range(0, 100)]
        public double Disponibilidade { get; set; }

        public DateTime DataAtualizacao { get; set; } = DateTime.Now;
    }
}
