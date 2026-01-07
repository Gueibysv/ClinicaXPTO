using ClinicaAPI.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicaAPI.DAL
{
    public class DataContext: DbContext
    {

        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
                                                                                    
        }

        public DbSet<Utilizador> Utilizadores{ get; set; }
        public DbSet<Profissional> Profissionais { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<AtoClinico> AtoClinicos { get; set; }
        public DbSet<PedidoAtoClinico> PedidoAtoClinicos { get; set; }
        public DbSet<SubsistemaSaude> SubsistemaSaudes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Chave composta para tabela de ligação
            modelBuilder.Entity<PedidoAtoClinico>()
                .HasKey(pac => new { pac.PedidoId, pac.AtoClinicoId });

            // Índices únicos
            modelBuilder.Entity<Utilizador>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<AtoClinico>()
                .HasIndex(a => a.Nome)
                .IsUnique();

            modelBuilder.Entity<Profissional>()
                .HasIndex(p => p.Nome)
                .IsUnique();

            modelBuilder.Entity<SubsistemaSaude>()
                .HasIndex(s => s.Nome)
                .IsUnique();

            // Enum para Tipo de Usuário
            modelBuilder.Entity<Utilizador>()
                .Property(u => u.TipoUtilizador)
                .HasConversion<int>();

            // Enum para Estado do Pedido
            modelBuilder.Entity<Pedido>()
                .Property(p => p.EstadoPedido)
                .HasConversion<int>();

            base.OnModelCreating(modelBuilder);
        }

    }
}
