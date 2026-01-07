using AutoMapper;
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
    public class ProfissionalServices : IProfissionalServices
    {
        private readonly IProfissionalRepository profissionalRepository;
        private readonly IMapper mapper;

        public ProfissionalServices(IProfissionalRepository profissionalRepository, IMapper mapper) 
        {
                this.profissionalRepository = profissionalRepository;
            this.mapper = mapper;
            
        
        }   
        public bool CreateProfissional(ProfissionalDTO profissionaldto)
        {
            return profissionalRepository.CreateProfissional(profissionaldto);
        }

        public IEnumerable<ProfissionalDTO> GetProfissionais()
        {
            return profissionalRepository.GetProfissionais();
        }

        public Profissional? GetProfissional(int id)
        {
            return profissionalRepository.GetProfissional(id);
        }

        public bool Save(ProfissionalDTO profissionaldto)
        {
           var profissional = mapper.Map<Profissional>(profissionaldto);
            return profissionalRepository.Save(profissional);
        }

        public bool UpdateProfissional(int id, ProfissionalDTO profissionaldto)
        {
            var profissional = profissionalRepository.GetProfissional(id);
            if (profissional == null) {
                return false;
            }
            mapper.Map(profissionaldto, profissional);
            return profissionalRepository.UpdateProfissional(profissional);
        }
    }
}
