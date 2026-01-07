using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Model
{
    public class Pedido
    {

        [Key]
        public int PedidoId { get; set; }

        [ForeignKey(nameof(Utilizador))]
        public int? UtilizadorId { get; set; }
        public Utilizador Utilizador { get; set; }

        [Required]
        public EstadoPedido EstadoPedido { get; set; }

        [ForeignKey(nameof(SubsistemaSaude))]
        public int SubsistemaSaudeId { get; set; }
        public SubsistemaSaude SubsistemaSaude { get; set; }

        [ForeignKey(nameof(Profissional))]
        public int? ProfissionalId { get; set; }
        public Profissional Profissional { get; set; }

        [Required]
        public DateTime DataSolicitadaInicio { get; set; }

        [Required]
        public DateTime DataSolicitadaFim { get; set; }

        [Required]
        public TimeSpan HoraSolicitada { get; set; }

        public string Observacoes { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;

        public ICollection<PedidoAtoClinico> PedidosAtosClinicos { get; set; }


    }



    public enum EstadoPedido {

        Pedido,
        Agendado,
        Realizado
    }
}
