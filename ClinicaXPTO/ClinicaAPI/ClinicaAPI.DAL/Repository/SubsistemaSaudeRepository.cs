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

namespace ClinicaAPI.DAL.Repository
{
    public class SubsistemaSaudeRepository : ISubsistemaSaudeRepository
    {
        private readonly DataContext dataContext;
        private readonly IMapper mapper;


        public SubsistemaSaudeRepository (DataContext dataContext, IMapper mapper) { 
            this.dataContext = dataContext;
            this.mapper = mapper;
        
        }

        public bool CreateSubsistema (SubsistemaSaudeDTO subsistemaSaudedto)
        {
            var subsistemasaude = mapper.Map<SubsistemaSaude>(subsistemaSaudedto);
            return Save (subsistemasaude);
        }

        public bool DeleteSubsitemaSaude(SubsistemaSaude subsistemaSaude)
        {
           dataContext.SubsistemaSaudes.Remove(subsistemaSaude);

            return dataContext.SaveChanges() > 0? true: false;
        }

        public IQueryable<SubsistemaSaudeDTO> GetSubsistemasSaude()
        {
           
            var subsistemasaude = dataContext.SubsistemaSaudes.ToList(); // Carrega na lista de susbsitema na base de dados 
            var  subsitemasaudeDTO = mapper.Map<List<SubsistemaSaudeDTO>>(subsistemasaude); // Converte usando o AutoMapper
            return subsitemasaudeDTO.AsQueryable();

        }

        public SubsistemaSaude? GetSubsitema(int id)
        {
            return dataContext.SubsistemaSaudes.FirstOrDefault(s => s.SubsistemaSaudeId == id);
        }

        public bool Save(SubsistemaSaude subsistemaSaude)
        {
            dataContext.SubsistemaSaudes.Add(subsistemaSaude); // Adiciona o subsistema na lista 
            var saved = dataContext.SaveChanges(); // Salva as alteraçoes na base de dados 
            return saved > 0? true: false;
        }

        public bool UpdateSubsitemaSaude(SubsistemaSaude subsistemaSaude)
        {
           dataContext.SubsistemaSaudes.Update(subsistemaSaude);
            var saved = dataContext.SaveChanges();
            return saved > 0? true: false; 
        }
    }
}
