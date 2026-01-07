using ClinicaAPI.DTO;
using ClinicaAPI.Services;
using ClinicaAPI.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace ClinicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : Controller
    {
        private readonly IPedidoServices pedidoServices;

        public PedidoController (IPedidoServices pedidoServices)
        {
            this.pedidoServices = pedidoServices;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<PedidoDTO>))]
        public IEnumerable GetPedidos()
        {
            return pedidoServices.GetPedidos();
        }

        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public bool CreatePedido([FromBody] PedidoDTO pedidodto)
        {

            return pedidoServices.CreatePedido(pedidodto);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public bool UpdatePedido(int id, [FromBody] PedidoDTO pedidodto)
        {

            return pedidoServices.UpdatePedido(id, pedidodto);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public bool DeletePedido(int id)
        {

            return pedidoServices.DeletePedido(id);

        }
    }
}
