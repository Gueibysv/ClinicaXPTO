using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Model
{
    public class Profissional
    {

        [Key]
        public int ProfissionalId { get; set; }

        [Required, MaxLength(100)]
        public string Nome { get; set; }

        [Required, MaxLength(100)]
        public string Especialidade { get; set; }

        public ICollection<Pedido> Pedidos { get; set; }





    }
}
