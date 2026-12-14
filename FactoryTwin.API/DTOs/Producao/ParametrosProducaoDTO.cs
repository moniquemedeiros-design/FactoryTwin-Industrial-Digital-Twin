
using System;
using System.ComponentModel.DataAnnotations;

namespace FactoryTwin.API.DTOs.Producao
{
    public class ParametrosProducaoDTO
    {
        public int Id { get; set; }

        [Required]
        public int LinhaProducaoId { get; set; }

        [Range(1, 100000)]
        public int MetaProducao { get; set; }

        [Range(1, 1440)]
        public int TempoDisponivelMinutos { get; set; }

        [Range(0, 100)]
        public double TaxaDefeitos { get; set; }

        [Range(0, 100)]
        public double Disponibilidade { get; set; }

        public DateTime DataAtualizacao { get; set; }
    }
}
