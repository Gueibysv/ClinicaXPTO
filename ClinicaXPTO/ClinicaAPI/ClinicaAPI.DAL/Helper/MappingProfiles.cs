using AutoMapper;
using ClinicaAPI.DTO;
using ClinicaAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.DAL.Helper
{
    public class MappingProfiles : Profile
    {





         public MappingProfiles() {

            CreateMap<Utilizador, UtilizadorDTO>();
            CreateMap<UtilizadorDTO, Utilizador>();
            CreateMap<SubsistemaSaude, SubsistemaSaudeDTO>();
            CreateMap<SubsistemaSaudeDTO, SubsistemaSaude>();
            CreateMap<Profissional, ProfissionalDTO>();
            CreateMap<ProfissionalDTO, Profissional>();
            CreateMap<Pedido, PedidoDTO>();
            CreateMap<PedidoDTO, Pedido>();





        }
    }
}
