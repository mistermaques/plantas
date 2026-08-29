namespace PlantCare.Api.Entities;

public class Leitura
{
    public long Id { get; set; }

    public int DispositivoId { get; set; }

    public decimal Temperatura { get; set; }

    public decimal UmidadeSolo { get; set; }

    public bool ReservatorioComAgua { get; set; }

    public string StatusTemperatura { get; set; } = string.Empty;

    public string StatusUmidadeSolo { get; set; } = string.Empty;

    public string StatusGeral { get; set; } = string.Empty;

    public DateTime DataHoraLeitura { get; set; }

    public DateTime DataRecebimento { get; set; } = DateTime.UtcNow;

    public Dispositivo Dispositivo { get; set; } = null!;
}