namespace capra.core.application.DTOs
{
    public class AdocaoDTO
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int AnimalId { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataConclusao { get; set; }
        public bool Status { get; set; }
    }
}
