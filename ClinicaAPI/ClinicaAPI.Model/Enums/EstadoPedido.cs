using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Model.Enums
{
    public enum EstadoPedido
    {
        Pedido = 1,
        Agendado = 2,
        Realizado = 3,
        Reagendado = 4,
        Cancelado = 5, 
        Solicitação_cancelamento = 6,
        Solicitação_reagendamento= 7,
    }

}
