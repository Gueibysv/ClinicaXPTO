using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Shared.Services
{
    public interface ISubsistemaSaudeServices
    {
        public IEnumerable<SubsistemaSaudeDTO> GetSubsistemasSaude();

        public bool CreateSubsistema(SubsistemaSaudeDTO subsistemaSaudedto);
        public SubsistemaSaude? GetSubsitema(int id);

        public bool UpdateSubsitemaSaude(int id,SubsistemaSaudeDTO subsistemaSaudedto);

        public bool DeleteSubsitemaSaude(int id);
        public bool Save(SubsistemaSaudeDTO subsistemaSaudedto);



    }
}
