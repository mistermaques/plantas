namespace PlantCare.Api.DTOs;

public class ReceberLeituraDto
{
    public string DeviceId { get; set; } = string.Empty;

    public DadosLeituraDto Leituras { get; set; } = new();

    public DateTime DataHora { get; set; }
}

public class DadosLeituraDto
{
    public decimal Temperatura { get; set; }

    public decimal UmidadeSolo { get; set; }

    public bool ReservatorioComAgua { get; set; }
}