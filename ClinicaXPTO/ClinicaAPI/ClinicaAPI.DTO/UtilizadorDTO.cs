namespace ClinicaAPI.DTO
{
    public class UtilizadorDTO
    {
        public int UtilizadorId { get; set; }
        public string? NumeroUsuario { get; set; }
        public string NomeCompleto { get; set; }
        public string Email { get; set; }
        public string Genero { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string Telefone { get; set; }
        public string Endereco { get; set; }
        public string FotografiaUrl { get; set; }
        public TipoUsuario TipoUsuario { get; set; }
    }
    public enum TipoUsuario
    {
        Anonimo,
        Registado,
        Administrativo,
        Administrador

    }
}
