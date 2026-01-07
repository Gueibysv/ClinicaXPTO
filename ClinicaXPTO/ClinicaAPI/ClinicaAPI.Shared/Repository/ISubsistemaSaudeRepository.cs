using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Shared.Repository
{
    public interface ISubsistemaSaudeRepository
    {
     
        public IQueryable<SubsistemaSaudeDTO> GetSubsistemasSaude();

        public bool CreateSubsistema(SubsistemaSaudeDTO subsistemaSaudedto);

        public SubsistemaSaude? GetSubsitema(int id);

        public bool UpdateSubsitemaSaude(SubsistemaSaude subsistemaSaude);

        public bool DeleteSubsitemaSaude(SubsistemaSaude subsistemaSaude);

        public  bool Save (SubsistemaSaude subsistemaSaude);

    }
}
