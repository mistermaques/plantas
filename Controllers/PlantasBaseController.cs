using Microsoft.AspNetCore.Mvc;
using PlantCare.Api.DTOs;
using PlantCare.Api.Entities;
using PlantCare.Api.Services;

namespace PlantCare.Api.Controllers;

[ApiController]
[Route("api/plantas-base")]
public class PlantasBaseController : ControllerBase
{
    private readonly PlantaBaseService _service;

    public PlantasBaseController(PlantaBaseService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(
        CadastrarPlantaBaseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NomePopular))
            return BadRequest("Nome da planta é obrigatório.");

        if (dto.TemperaturaMinima >= dto.TemperaturaMaxima)
            return BadRequest("Temperatura mínima deve ser menor que a máxima.");

        if (dto.UmidadeSoloMinima >= dto.UmidadeSoloMaxima)
            return BadRequest("Umidade mínima deve ser menor que a máxima.");

        var existente =
            await _service.BuscarPorNomeAsync(dto.NomePopular);

        if (existente != null)
            return Conflict("Já existe uma planta cadastrada com esse nome.");

        var planta =
            await _service.CadastrarAsync(dto);

        return CreatedAtAction(
            nameof(BuscarPorId),
            new { id = planta.Id },
            Converter(planta));
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var plantas =
            await _service.ListarTodasAsync();

        return Ok(
            plantas.Select(Converter));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        var planta =
            await _service.BuscarPorIdAsync(id);

        if (planta == null)
            return NotFound();

        return Ok(Converter(planta));
    }

    private static PlantaBaseResponseDto Converter(PlantaBase planta)
    {
        return new PlantaBaseResponseDto
        {
            Id = planta.Id,
            NomePopular = planta.NomePopular,

            TemperaturaMinima = planta.TemperaturaMinima,
            TemperaturaMaxima = planta.TemperaturaMaxima,

            UmidadeSoloMinima = planta.UmidadeSoloMinima,
            UmidadeSoloMaxima = planta.UmidadeSoloMaxima,

            IntervaloIrrigacaoHoras = planta.IntervaloIrrigacaoHoras,

            Descricao = planta.Descricao,

            CuidadosAdicionais = planta.CuidadosAdicionais,

            Observacoes = planta.Observacoes,

            Ativo = planta.Ativo,

            DataCadastro = planta.DataCadastro
        };
    }
}