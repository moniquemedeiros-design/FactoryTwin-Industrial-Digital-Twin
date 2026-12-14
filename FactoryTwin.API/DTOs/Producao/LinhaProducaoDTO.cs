
using System;
using System.ComponentModel.DataAnnotations;

namespace FactoryTwin.API.DTOs.Producao
{
    public class LinhaProducaoDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descricao { get; set; }

        public bool Ativa { get; set; }

        public DateTime DataCriacao { get; set; }
    }
}
