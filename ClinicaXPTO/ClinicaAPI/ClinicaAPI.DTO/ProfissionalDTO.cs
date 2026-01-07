using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.DTO
{
    public class ProfissionalDTO
    {
     
        public int ProfissionalId { get; set; }
        public string Nome { get; set; }
        public string Especialidade { get; set; }
        public ICollection<PedidoDTO> Pedidos { get; set; }

    }
}
