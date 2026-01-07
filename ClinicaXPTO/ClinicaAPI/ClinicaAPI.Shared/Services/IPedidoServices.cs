using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Shared.Services
{
    public interface IPedidoServices
    {

        public IEnumerable<PedidoDTO> GetPedidos();

        public bool CreatePedido(PedidoDTO pedidodto);

        public Pedido? GetPediddo(int id);

        public bool UpdatePedido(int id, PedidoDTO pedidodto);

        public bool DeletePedido(int id);

        public bool Save(PedidoDTO pedidodto);


    }
}
