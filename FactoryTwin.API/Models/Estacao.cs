
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FactoryTwin.API.Models
{
    public class Estacao
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descricao { get; set; }

        public int LinhaProducaoId { get; set; }

        [ForeignKey(nameof(LinhaProducaoId))]
        public LinhaProducao? LinhaProducao { get; set; }

        public bool Ativa { get; set; } = true;

        // Relacionamento com máquinas
        public ICollection<Maquina> Maquinas { get; set; } = new List<Maquina>();
    }
}
