namespace PlantCare.Api.DTOs;

public class ResultadoLeituraDto
{
    public bool Sucesso { get; set; }

    public string Mensagem { get; set; } = string.Empty;

    public string? StatusTemperatura { get; set; }

    public string? StatusUmidadeSolo { get; set; }

    public string? StatusGeral { get; set; }

    public long? LeituraId { get; set; }
}