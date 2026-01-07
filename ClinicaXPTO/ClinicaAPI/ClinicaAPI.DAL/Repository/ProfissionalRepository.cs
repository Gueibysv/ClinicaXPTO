using AutoMapper;
using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using ClinicaAPI.Shared.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ClinicaAPI.DAL.Repository
{
    public class ProfissionalRepository : IProfissionalRepository
    {
        private readonly DataContext dataContext;
        private readonly IMapper mapper;


        public ProfissionalRepository(DataContext dataContext, IMapper mapper) { 
        
            this.dataContext = dataContext;
            this.mapper = mapper;
        
        }
        public bool CreateProfissional(ProfissionalDTO profissionaldto)
        {
           var profissional = mapper.Map<Profissional>(profissionaldto);
            return Save(profissional);
        }

        public IQueryable<ProfissionalDTO> GetProfissionais()
        {
           var profissional = dataContext.Profissionais.ToList(); // Carrega  a lista de profissionais da base de dados 
           var profissionaldto = mapper.Map <List<ProfissionalDTO>>(profissional); // Converte usando o AutoMapper
            return profissionaldto.AsQueryable(); // Retorna profissionais DTO

        }

        public Profissional? GetProfissional(int id)
        {
            return dataContext.Profissionais.First(p => p.ProfissionalId == id); // Procura e retorna um Profissioal caso o id exista
        }

        public bool Save(Profissional profissional)
        {
           dataContext.Profissionais.Add (profissional);
            return dataContext.SaveChanges() > 0 ? true : false;
        }

        public bool UpdateProfissional(Profissional profissional)
        {
            dataContext.Profissionais.Update(profissional);
            return dataContext.SaveChanges() > 0 ? true : false;
        }
    }
}
