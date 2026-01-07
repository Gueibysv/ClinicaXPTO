using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.DTO
{
    public class PedidoAtoClinicoDTO
    {

       
        public int PedidoId { get; set; }
        public PedidoDTO Pedido { get; set; }

        public int AtoClinicoId { get; set; }
        public AtoClinicoDTO AtoClinico { get; set; }


    }
}
