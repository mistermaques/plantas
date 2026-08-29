using PlantCare.Api.Entities;

namespace PlantCare.Api.DTOs;

public class ResultadoVinculoDispositivoDto
{
    public bool Sucesso { get; set; }

    public string Mensagem { get; set; } = string.Empty;

    public Dispositivo? Dispositivo { get; set; }
}