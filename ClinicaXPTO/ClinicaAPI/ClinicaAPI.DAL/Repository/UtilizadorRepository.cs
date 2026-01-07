using AutoMapper;
using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using ClinicaAPI.Shared.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.DAL.Repository
{
    public class UtilizadorRepository : IUtilizadorRepository
    {

        private readonly DataContext dataContext;
        private readonly IMapper mapper;

        public UtilizadorRepository (DataContext dataContext, IMapper mapper)
        {
            this.dataContext = dataContext;
            this.mapper = mapper;   

        }

        public bool AtivarUtilizador(UtilizadorDTO utilizadordto)
        {
            throw new NotImplementedException();
        }

        public bool CreateUtilizador(UtilizadorDTO utilizadordto)
        {
            var utilizador = mapper.Map<Utilizador>(utilizadordto);
            return Save(utilizador);

        }

        public Utilizador? GetUtilizador(int id)
        {
          
           return dataContext.Utilizadores.FirstOrDefault(u => u.UtilizadorId == id); 
        }

        public IQueryable<UtilizadorDTO> GetUtilizadores()
        {
            var utlizadores = dataContext.Utilizadores.ToList(); // Carrega do banco de dados
            var utilizadoresDTO = mapper.Map<List<UtilizadorDTO>>(utlizadores); // Converte com AutoMapper
            return utilizadoresDTO.AsQueryable(); ;
        }

        public bool Save(Utilizador utilizadordto)
        {
           
               dataContext.Utilizadores.Add(utilizadordto); // Adiciona o usuario a lista 
            var saved = dataContext.SaveChanges(); // Salva na base de dados 

            return saved > 0 ? true : false;
        }

        public bool UpdateUtilizador(Utilizador utilizadordto)
        {
            dataContext.Utilizadores.Update(utilizadordto);

            return dataContext.SaveChanges() > 0;
        }

        public bool UtilizadorExiste(int UsuarioID)
        {
            throw new NotImplementedException();
        }
    }
}
