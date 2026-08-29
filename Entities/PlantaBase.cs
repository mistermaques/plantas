namespace PlantCare.Api.Entities;

public class PlantaBase
{
    public int Id { get; set; }

    public string NomePopular { get; set; } = string.Empty;

    public decimal TemperaturaMinima { get; set; }

    public decimal TemperaturaMaxima { get; set; }

    public decimal UmidadeSoloMinima { get; set; }

    public decimal UmidadeSoloMaxima { get; set; }

    public int? IntervaloIrrigacaoHoras { get; set; }

    public string? Descricao { get; set; }

    public string? CuidadosAdicionais { get; set; }

    public string? Observacoes { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
}