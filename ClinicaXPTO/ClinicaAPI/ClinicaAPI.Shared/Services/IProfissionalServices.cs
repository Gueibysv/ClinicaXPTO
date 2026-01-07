using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Shared.Services
{
    public interface IProfissionalServices
    {

        public IEnumerable<ProfissionalDTO> GetProfissionais();
        Profissional? GetProfissional(int id);
        public bool CreateProfissional(ProfissionalDTO profissionaldto);
        public bool UpdateProfissional(int id, ProfissionalDTO profissionaldto);
        public bool Save(ProfissionalDTO profissionaldto);




    }
}
