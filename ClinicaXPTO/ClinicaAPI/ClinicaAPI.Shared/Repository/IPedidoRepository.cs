using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Shared.Repository
{
    public interface IPedidoRepository
    {

        public IQueryable<PedidoDTO> GetPedidos();

        public bool CreatePedido(PedidoDTO pedidodto);

        public Pedido? GetPediddo(int id);

        public bool UpdatePedido(Pedido pedido);

        public bool DeletePedido(Pedido pedido);

        public bool Save(Pedido pedido);

    }
}
