using ClinicaAPI.DTO;
using ClinicaAPI.Services;
using ClinicaAPI.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace ClinicaAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class SubsistemaSaudeController : Controller
    {
        private readonly ISubsistemaSaudeServices subsistemaSaudeServices;



        public SubsistemaSaudeController(ISubsistemaSaudeServices subsistemaSaudeServices) { 
        
            this.subsistemaSaudeServices = subsistemaSaudeServices; 
        
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<SubsistemaSaudeDTO>))]
        public IEnumerable GetSusbsistemasSaude()
        {
            return subsistemaSaudeServices.GetSubsistemasSaude();
        }


        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public bool CreateSubsitema([FromBody] SubsistemaSaudeDTO subsistemaSaudedto)
        {

            return subsistemaSaudeServices.CreateSubsistema(subsistemaSaudedto);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public bool UpdateSubsistemaSaude(int id, [FromBody] SubsistemaSaudeDTO subsistemaSaudedto)
        {

            return subsistemaSaudeServices.UpdateSubsitemaSaude(id, subsistemaSaudedto);

        }

        [HttpDelete("{id}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public bool DeleteSubsitemaSaude (int id)
        {

            return subsistemaSaudeServices.DeleteSubsitemaSaude(id);

        }




    }
}
