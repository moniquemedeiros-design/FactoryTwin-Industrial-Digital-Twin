
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FactoryTwin.API.Models
{
    public class LinhaProducao
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descricao { get; set; }

        public bool Ativa { get; set; } = true;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        // Relacionamento com estações
        public ICollection<Estacao> Estacoes { get; set; } = new List<Estacao>();

        // Relacionamento com simulações
        public ICollection<Simulacao> Simulacoes { get; set; } = new List<Simulacao>();

        // Relacionamento um para um com parâmetros
        public ParametrosProducao? ParametrosProducao { get; set; }

        // Relacionamento com históricos
        public ICollection<HistoricoProducao> HistoricosProducao { get; set; } = new List<HistoricoProducao>();
    }
}
