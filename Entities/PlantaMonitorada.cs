namespace PlantCare.Api.Entities;

public class PlantaMonitorada
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public int PlantaBaseId { get; set; }

    public string NomePersonalizado { get; set; } = string.Empty;

    public string? Localizacao { get; set; }

    public string? Observacoes { get; set; }

    public bool Ativa { get; set; } = true;

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public Usuario Usuario { get; set; } = null!;

    public PlantaBase PlantaBase { get; set; } = null!;
}