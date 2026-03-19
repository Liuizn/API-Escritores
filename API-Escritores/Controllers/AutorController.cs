using API_Escritores.Dto.Autor;
using API_Escritores.Models;
using API_Escritores.Services.Autor;
using Microsoft.AspNetCore.Mvc;

namespace API_Escritores.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AutorController : ControllerBase
{
    private readonly IAutorInterface _autorInterface;
    public AutorController(IAutorInterface autorInterface)
    {
        _autorInterface = autorInterface;
    }

    [HttpGet("ListarAutores")]
    public async Task<ActionResult<ResponseModel<List<AutorModel>>>> ListarAutores()
    {
        var acao = await _autorInterface.ListarAutores();

        return Ok(acao);
    }

    [HttpGet("BuscarAutorPorId/{idAutor}")]
    public async Task<ActionResult<ResponseModel<AutorModel>>> BuscarAutorPorId(int idAutor)
    {
        var acao = await _autorInterface.BuscarAutorPorId(idAutor);

        return Ok(acao);
    }

    [HttpGet("BuscarAutorPorIdLivro/{idLivro}")]
    public async Task<ActionResult<ResponseModel<AutorModel>>> BuscarAutorPorIdLivro(int idLivro)
    {
        var acao = await _autorInterface.BuscarAutorPorIdLivro(idLivro);

        return Ok(acao);
    }

    [HttpPost("CriarAutor")]
    public async Task<ActionResult<ResponseModel<List<AutorModel>>>> CriarAutor(AutorCriacaoDto autorCriacaoDto)
    {
        var acao = await _autorInterface.CriarAutor(autorCriacaoDto);
        return Ok(acao);
    }

    [HttpPut("EditarAutor")]
    public async Task<ActionResult<ResponseModel<List<AutorModel>>>> EditarAutor(AutorEdicaoDto autorEdicaoDto)
    {
        var acao = await _autorInterface.EditarAutor(autorEdicaoDto);
        return Ok(acao);
    }

    [HttpDelete("ExcluirAutor/{idAutor}")]
    public async Task<ActionResult<ResponseModel<List<AutorModel>>>> ExcluirAutor(int idAutor)
    {
        var acao = await _autorInterface.ExcluirAutor(idAutor);
        return Ok(acao);
    }
}
