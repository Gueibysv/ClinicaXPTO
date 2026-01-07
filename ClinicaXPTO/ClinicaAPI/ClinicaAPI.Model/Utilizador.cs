using System.ComponentModel.DataAnnotations;

namespace ClinicaAPI.Model
{
    public class Utilizador
    {

        [Key]
        public int UtilizadorId { get; set; }

        [MaxLength(50)]
        public string? NumeroUtilizador { get; set; }

        [MaxLength(255)]
        public string FotografiaUrl { get; set; }

        [Required, MaxLength(100)]
        public string NomeCompleto { get; set; }

        public DateTime? DataNascimento { get; set; }

        [MaxLength(10)]
        public string Genero { get; set; }

        [MaxLength(20)]
        public string Telefone { get; set; }

        [MaxLength(100), EmailAddress]
        public string Email { get; set; }

        public string Endereco { get; set; }

        [Required]
        public TipoUtilizador TipoUtilizador { get; set; }

        public bool EstaRegistrado { get; set; }

        public ICollection<Pedido> Pedidos { get; set; }

    }

    public enum TipoUtilizador { 
        Anonimo,
        Registado,
        Administrativo,
        Administrador
    
    }
}
