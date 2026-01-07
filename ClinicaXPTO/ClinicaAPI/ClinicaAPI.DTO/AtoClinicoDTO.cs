using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.DTO
{
    public class AtoClinicoDTO
    {

       
        public int AtoClinicoId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }

        public ICollection<PedidoAtoClinicoDTO> PedidosAtosClinicos { get; set; }




    }
}
