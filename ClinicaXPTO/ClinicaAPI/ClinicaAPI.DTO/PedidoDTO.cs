using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.DTO
{
    public class PedidoDTO
    {
        public int PedidoId { get; set; }
        public int? UsuarioId { get; set; }
        public EstadoPedido EstadoPedido { get; set; }
        public int SubsistemaSaudeId { get; set; }
        public int? ProfissionalId { get; set; }
        public DateTime DataSolicitadaInicio { get; set; }
        public DateTime DataSolicitadaFim { get; set; }
       
        public string Observacoes { get; set; }

        public ICollection<PedidoAtoClinicoDTO> PedidosAtosClinicos { get; set; }
    }
    public enum EstadoPedido
    {

        Pedido,
        Agendado,
        Realizado
    }

}

