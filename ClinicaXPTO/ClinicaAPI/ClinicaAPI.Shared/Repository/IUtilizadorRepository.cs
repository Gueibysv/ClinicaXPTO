using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Shared.Repository
{
    public interface IUtilizadorRepository
    {
        public IQueryable<UtilizadorDTO> GetUtilizadores();
        Utilizador?GetUtilizador(int id);
        public bool UtilizadorExiste(int UtilizadorID);
        public bool CreateUtilizador(UtilizadorDTO utilizadordto);
        public bool UpdateUtilizador(Utilizador utilizadordto);
        public bool AtivarUtilizador(UtilizadorDTO utilizadordto);
        public bool Save(Utilizador utilizadordto);


    }
}
