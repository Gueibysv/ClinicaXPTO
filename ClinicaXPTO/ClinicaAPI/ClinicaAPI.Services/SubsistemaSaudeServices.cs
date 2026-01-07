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
    public class SubsistemaSaudeServices : ISubsistemaSaudeServices
    {
        private readonly ISubsistemaSaudeRepository subsistemaSaudeRepository;
        private readonly IMapper mapper;

        public SubsistemaSaudeServices(ISubsistemaSaudeRepository subsistemaSaudeRepository, IMapper mapper) { 
        
            this.subsistemaSaudeRepository = subsistemaSaudeRepository;
            this.mapper = mapper;
        
        }

        public bool CreateSubsistema(SubsistemaSaudeDTO subsistemaSaudedto)
        {
            return subsistemaSaudeRepository.CreateSubsistema(subsistemaSaudedto);
        }

        public bool DeleteSubsitemaSaude(int id)
        {
            var subsistemasaude = subsistemaSaudeRepository.GetSubsitema(id);
            if (subsistemasaude == null)
            {
                return false;
            }
            return subsistemaSaudeRepository.DeleteSubsitemaSaude(subsistemasaude);
        }

        public IEnumerable<SubsistemaSaudeDTO> GetSubsistemasSaude()
        {
            return subsistemaSaudeRepository.GetSubsistemasSaude();
        }

        public SubsistemaSaude? GetSubsitema(int id)
        {
           return subsistemaSaudeRepository.GetSubsitema(id);
        }

        public bool Save(SubsistemaSaudeDTO subsistemaSaudedto)
        {
            var subsistemaSaude = mapper.Map<SubsistemaSaude>(subsistemaSaudedto);
            return subsistemaSaudeRepository.Save(subsistemaSaude);
        }

        public bool UpdateSubsitemaSaude(int id, SubsistemaSaudeDTO subsistemaSaudedto)
        {
            var subsistemasaude = subsistemaSaudeRepository.GetSubsitema(id);
            if (subsistemasaude == null)
            {
                return false;
            }
            mapper.Map(subsistemaSaudedto, subsistemasaude);
            return subsistemaSaudeRepository.UpdateSubsitemaSaude(subsistemasaude);


        }
    }
}
