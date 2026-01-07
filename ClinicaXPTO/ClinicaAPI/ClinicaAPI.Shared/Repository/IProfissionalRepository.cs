using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Shared.Repository
{
    public interface IProfissionalRepository
    {
        public IQueryable<ProfissionalDTO> GetProfissionais();
        Profissional? GetProfissional(int id);
        public bool CreateProfissional(ProfissionalDTO profissionaldto);
        public bool UpdateProfissional(Profissional profissional);
        public bool Save(Profissional profissional);


    }
}
