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
    public class UtilizadorServices : IUtilizadorServices
    {

        private readonly IUtilizadorRepository utilizadorRepository;
        private readonly IMapper mapper;


        public UtilizadorServices (IUtilizadorRepository utilizadorRepository, IMapper mapper)
        {
            this.utilizadorRepository = utilizadorRepository;
            this.mapper = mapper;  

        }

        public bool AtivarUtilizador(UtilizadorDTO utilizadordto)
        {
            throw new NotImplementedException();
        }

        public bool CreateUtilizador(UtilizadorDTO utilizadordto)
        {   
            
            return utilizadorRepository.CreateUtilizador(utilizadordto);
        }

        public Utilizador? GetUtilizador(int id)
        {
           return utilizadorRepository.GetUtilizador(id);
        }

        public UtilizadorDTO GetUtilizador(string name)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<UtilizadorDTO> GetUtilizadores()
        {
           return utilizadorRepository.GetUtilizadores();
        }

        public bool Save(UtilizadorDTO utilizadordto)
        {
            var usuario = mapper.Map<Utilizador>(utilizadordto);
            return utilizadorRepository.Save(usuario);
        }

        public bool UpdateUtilizador(int id, UtilizadorDTO utilizadordto)
        {
            var utilizador = utilizadorRepository.GetUtilizador(id);
            if (utilizador == null ) {
                return false;
            }
            mapper.Map (utilizadordto, utilizador);
            return utilizadorRepository.UpdateUtilizador(utilizador);
        }

        public bool UtilizadorExiste(int UtilizadorID)
        {
            throw new NotImplementedException();
        }
    }
}
