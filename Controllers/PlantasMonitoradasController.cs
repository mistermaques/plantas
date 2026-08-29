using Microsoft.AspNetCore.Mvc;
using PlantCare.Api.DTOs;
using PlantCare.Api.Entities;
using PlantCare.Api.Services;

namespace PlantCare.Api.Controllers;

[ApiController]
[Route("api/plantas-monitoradas")]
public class PlantasMonitoradasController : ControllerBase
{
    private readonly PlantaMonitoradaService _service;

    public PlantasMonitoradasController(
        PlantaMonitoradaService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(
        CadastrarPlantaMonitoradaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NomePersonalizado))
        {
            return BadRequest(new
            {
                mensagem = "O nome da planta é obrigatório."
            });
        }

        var usuario =
            await _service.BuscarUsuarioAsync(dto.UsuarioId);

        if (usuario is null)
        {
            return BadRequest(new
            {
                mensagem = "Usuário não encontrado ou inativo."
            });
        }

        var plantaBase =
            await _service.BuscarPlantaBaseAsync(dto.PlantaBaseId);

        if (plantaBase is null)
        {
            return BadRequest(new
            {
                mensagem = "Planta base não encontrada ou inativa."
            });
        }

        var planta =
            await _service.CadastrarAsync(dto);

        var plantaCompleta =
            await _service.BuscarPorIdAsync(planta.Id);

        return CreatedAtAction(
            nameof(BuscarPorId),
            new { id = planta.Id },
            Converter(plantaCompleta!)
        );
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

        if (planta is null)
        {
            return NotFound(new
            {
                mensagem = "Planta monitorada não encontrada."
            });
        }

        return Ok(Converter(planta));
    }

    [HttpGet("usuario/{usuarioId:int}")]
    public async Task<IActionResult> ListarPorUsuario(
        int usuarioId)
    {
        var plantas =
            await _service.ListarPorUsuarioAsync(usuarioId);

        return Ok(
            plantas.Select(Converter));
    }

    private static PlantaMonitoradaResponseDto Converter(
        PlantaMonitorada planta)
    {
        return new PlantaMonitoradaResponseDto
        {
            Id = planta.Id,

            UsuarioId = planta.UsuarioId,
            NomeUsuario = planta.Usuario.Nome,

            PlantaBaseId = planta.PlantaBaseId,
            NomePlantaBase = planta.PlantaBase.NomePopular,

            NomePersonalizado = planta.NomePersonalizado,

            Localizacao = planta.Localizacao,

            Observacoes = planta.Observacoes,

            Ativa = planta.Ativa,

            DataCadastro = planta.DataCadastro
        };
    }
}