using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.Shared.Services
{
    public interface IUtilizadorServices
    {

        public IEnumerable <UtilizadorDTO> GetUtilizadores();
        Utilizador?GetUtilizador(int id);
        public bool CreateUtilizador(UtilizadorDTO utilizadordto);
        public bool UpdateUtilizador(int id, UtilizadorDTO utilizadordto);
        public bool AtivarUtilizador(UtilizadorDTO utilizadordto);
        public bool Save(UtilizadorDTO utilizadordto);



    }
}
