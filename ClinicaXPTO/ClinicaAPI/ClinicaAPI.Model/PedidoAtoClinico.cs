using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Model
{
    public class PedidoAtoClinico
    {


        [ForeignKey(nameof(Pedido))]
        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; }

        [ForeignKey(nameof(AtoClinico))]
        public int AtoClinicoId { get; set; }
        public AtoClinico AtoClinico { get; set; }

    }
}
