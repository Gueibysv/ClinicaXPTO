using AutoMapper;
using ClinicaAPI.DAL.Repository;
using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using ClinicaAPI.Shared.Repository;
using ClinicaAPI.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Services
{
    public class PedidoServices : IPedidoServices

    {
        private readonly IPedidoRepository pedidoRepository;
        private readonly IMapper mapper;

        public PedidoServices (IPedidoRepository pedidoRepository, IMapper mapper)
        {
            this.pedidoRepository = pedidoRepository;
            this.mapper = mapper;
        }
        public bool CreatePedido(PedidoDTO pedidodto)
        {
           return pedidoRepository.CreatePedido(pedidodto); 
        }
        public bool DeletePedido(int id)
        {
            var pedido = pedidoRepository.GetPediddo(id);
            if (pedido == null)
            {
                return false;
            }
            return pedidoRepository.DeletePedido(pedido);
        }
        public Pedido? GetPediddo(int id)
        {
           return pedidoRepository.GetPediddo(id);
        }
        public IEnumerable<PedidoDTO> GetPedidos()
        {
           return pedidoRepository.GetPedidos();
        }
        public bool Save(PedidoDTO pedidodto)
        {
          var pedido = mapper.Map<Pedido>(pedidodto);
            return pedidoRepository.Save(pedido);
        }
        public bool UpdatePedido(int id, PedidoDTO pedidodto)
        {
            var pedido = pedidoRepository.GetPediddo(id);
            if (pedido == null)
            {
                return false;
            }
            mapper.Map(pedidodto, pedido);
            return pedidoRepository.UpdatePedido(pedido);
        }
    }
}
