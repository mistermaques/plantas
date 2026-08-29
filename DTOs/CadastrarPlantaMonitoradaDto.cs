namespace PlantCare.Api.DTOs;

public class CadastrarPlantaMonitoradaDto
{
    public int UsuarioId { get; set; }

    public int PlantaBaseId { get; set; }

    public string NomePersonalizado { get; set; } = string.Empty;

    public string? Localizacao { get; set; }

    public string? Observacoes { get; set; }
}