namespace PlantCare.Api.DTOs;

public class LeituraResponseDto
{
    public long Id { get; set; }

    public string DeviceId { get; set; } = string.Empty;

    public decimal Temperatura { get; set; }

    public decimal UmidadeSolo { get; set; }

    public bool ReservatorioComAgua { get; set; }

    public string StatusTemperatura { get; set; } = string.Empty;

    public string StatusUmidadeSolo { get; set; } = string.Empty;

    public string StatusGeral { get; set; } = string.Empty;

    public DateTime DataHoraLeitura { get; set; }

    public DateTime DataRecebimento { get; set; }
}