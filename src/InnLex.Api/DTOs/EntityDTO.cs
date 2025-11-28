namespace InnLex.Api.Dtos
{
    public abstract class EntityDto
    {
        public Guid Id { get; set; }
    }

    public abstract class EntityFullDto
    {
        public Guid Id { get; set; }
        public DateTime CriadoEm { get; set; }
        public Guid? CriadoPorId { get; set; }
        public string? CriadoPor { get; set; }
        public DateTime? AlteradoEm { get; set; }
        public Guid? AlteradoPorId { get; set; }
        public string? AlteradoPor { get; set; }
    }
}
