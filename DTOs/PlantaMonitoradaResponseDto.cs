namespace PlantCare.Api.DTOs;

public class PlantaMonitoradaResponseDto
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string NomeUsuario { get; set; } = string.Empty;

    public int PlantaBaseId { get; set; }

    public string NomePlantaBase { get; set; } = string.Empty;

    public string NomePersonalizado { get; set; } = string.Empty;

    public string? Localizacao { get; set; }

    public string? Observacoes { get; set; }

    public bool Ativa { get; set; }

    public DateTime DataCadastro { get; set; }
}