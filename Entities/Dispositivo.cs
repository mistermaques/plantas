
namespace PlantCare.Api.Entities;

public class Dispositivo
{
    public int Id { get; set; }

    public string DeviceId { get; set; } = string.Empty;

    public int? UsuarioId { get; set; }

    public int? PlantaMonitoradaId { get; set; }

    public string Status { get; set; } = "PENDENTE";

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public DateTime? UltimaComunicacao { get; set; }

    public ICollection<Leitura> Leituras { get; set; } = new List<Leitura>();
}