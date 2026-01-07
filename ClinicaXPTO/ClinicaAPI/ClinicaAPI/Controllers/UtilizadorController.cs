using ClinicaAPI.DTO;
using ClinicaAPI.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Collections.Generic;

namespace ClinicaAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UtilizadorController : Controller
    {
        private readonly IUtilizadorServices utilizadorServices;
        public UtilizadorController(IUtilizadorServices utilizadorServices) { 
        
            this.utilizadorServices = utilizadorServices;
        
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<UtilizadorDTO>))]
        public IEnumerable GetUtilizadores()
        {
            return utilizadorServices.GetUtilizadores();
        }

        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public bool CreateUtilizador([FromBody] UtilizadorDTO utilizadordto)
        {
            
            return utilizadorServices.CreateUtilizador(utilizadordto);
        }


        [HttpPut("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public bool UpdateUtilizador(int id, [FromBody] UtilizadorDTO updateUtilizador)
        {
            
            return utilizadorServices.UpdateUtilizador(id, updateUtilizador);

        }


    }
}
