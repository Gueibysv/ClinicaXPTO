using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Model
{
    public class AtoClinico
    {

        [Key]
        public int AtoClinicoId { get; set; }

        [Required, MaxLength(100)]
        public string Nome { get; set; }

        public string Descricao { get; set; }

        public ICollection<PedidoAtoClinico> PedidosAtosClinicos { get; set; }


    }
}
