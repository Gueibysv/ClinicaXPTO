using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Model
{
    public class SubsistemaSaude
    {

        [Key]
        public int SubsistemaSaudeId { get; set; }

        [Required, MaxLength(50)]
        public string Nome { get; set; }

        public ICollection<Pedido> Pedidos { get; set; }
    }



}

