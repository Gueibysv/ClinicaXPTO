using AutoMapper;
using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using ClinicaAPI.Shared.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.DAL.Repository
{
    public class PedidoRepository : IPedidoRepository

    {
        private readonly DataContext dataContext;
        private readonly IMapper mapper;



        public PedidoRepository (DataContext dataContext, IMapper mapper)
        {
            this.dataContext = dataContext;
            this.mapper = mapper;
        }
        public bool CreatePedido(PedidoDTO pedidodto)
        {
            var pedido = mapper.Map<Pedido>(pedidodto);
            return Save(pedido);
        }

        public bool DeletePedido(Pedido pedido)
        {
            dataContext.Remove(pedido);
            return dataContext.SaveChanges() > 0 ? true : false;
        }

        public Pedido? GetPediddo(int id)
        {
            return dataContext.Pedidos.FirstOrDefault(u => u.ProfissionalId == id);
        }

        public IQueryable<PedidoDTO> GetPedidos()
        {
            var pedidos = dataContext.Pedidos.ToList();
            var pedidosdto = mapper.Map<List<PedidoDTO>>(pedidos);
            return pedidosdto.AsQueryable();
        }

        public bool Save(Pedido pedido)
        {
           dataContext.Pedidos.Add(pedido);
           return dataContext.SaveChanges () > 0? true: false;
        }

        public bool UpdatePedido(Pedido pedido)
        {
            dataContext.Update(pedido);
            return dataContext.SaveChanges() > 0 ? true : false;
        }
    }
}
