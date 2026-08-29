using Microsoft.AspNetCore.Mvc;
using PlantCare.Api.DTOs;
using PlantCare.Api.Services;
using PlantCare.Api.Entities;

namespace PlantCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _usuarioService;

    public UsuariosController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(
        [FromBody] CadastrarUsuarioDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            return BadRequest(new
            {
                mensagem = "O nome é obrigatório."
            });
        }

        if (string.IsNullOrWhiteSpace(dto.Email))
        {
            return BadRequest(new
            {
                mensagem = "O e-mail é obrigatório."
            });
        }

        if (string.IsNullOrWhiteSpace(dto.Senha))
        {
            return BadRequest(new
            {
                mensagem = "A senha é obrigatória."
            });
        }

        if (dto.Senha.Length < 8)
        {
            return BadRequest(new
            {
                mensagem = "A senha deve possuir pelo menos 8 caracteres."
            });
        }

        var usuarioExistente =
            await _usuarioService.BuscarPorEmailAsync(dto.Email);

        if (usuarioExistente is not null)
        {
            return Conflict(new
            {
                mensagem = "Já existe um usuário cadastrado com este e-mail."
            });
        }

        var usuario = await _usuarioService.CadastrarAsync(dto);

        return CreatedAtAction(
            nameof(BuscarPorId),
            new { id = usuario.Id },
            ConverterParaResponse(usuario)
        );
    }

    [HttpGet]
    public async Task<IActionResult> ListarTodos()
    {
        var usuarios = await _usuarioService.ListarTodosAsync();

        var resposta = usuarios
            .Select(ConverterParaResponse)
            .ToList();

        return Ok(resposta);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        var usuario = await _usuarioService.BuscarPorIdAsync(id);

        if (usuario is null)
        {
            return NotFound(new
            {
                mensagem = "Usuário não encontrado."
            });
        }

        return Ok(ConverterParaResponse(usuario));
    }

    private static UsuarioResponseDto ConverterParaResponse(
    Usuario usuario)
    {
        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Ativo = usuario.Ativo,
            DataCadastro = usuario.DataCadastro
        };
    }
}