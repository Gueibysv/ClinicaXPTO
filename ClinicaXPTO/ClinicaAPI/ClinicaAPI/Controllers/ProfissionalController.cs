using ClinicaAPI.DTO;
using ClinicaAPI.Services;
using ClinicaAPI.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace ClinicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfissionalController : Controller
    {
        private readonly IProfissionalServices profissionalServices;

        public ProfissionalController (IProfissionalServices profissionalServices)
        {

            this.profissionalServices = profissionalServices;


        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<ProfissionalDTO>))]
        public IEnumerable GetProfissiobnais()
        {
            return profissionalServices.GetProfissionais();
        }
        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public bool CreateProfissional([FromBody] ProfissionalDTO profissionaldto)
        {

            return profissionalServices.CreateProfissional(profissionaldto);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public bool UpdateProfissional(int id, [FromBody] ProfissionalDTO profissionaldto)
        {

            return profissionalServices.UpdateProfissional(id, profissionaldto);

        }


    }
}
