using API_Escritores.Dto.Livro;
using API_Escritores.Services.Livro;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Escritores.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LivroController : ControllerBase
{
    private readonly ILivroInterface _livroInterface;
    public LivroController(ILivroInterface livroInterface)
    {
        _livroInterface = livroInterface;   
    }

    [HttpGet("ListarLivros")]
    public async Task<IActionResult> ListarLivros()
    {
        var acao = await _livroInterface.ListarLivros();

        return Ok(acao);
    }

    [HttpGet("ListarLivrosPorId/{idLivro}")]
    public async Task<IActionResult> ListarLivrosPorId(int idLivro)
    {
        var acao = await _livroInterface.ListarLivrosPorId(idLivro);
        return Ok(acao);
    }

    [HttpGet("ListarLivrosPorIdAutor/{idAutor}")]
    public async Task<IActionResult> ListarLivrosPorIdAutor(int idAutor)
    {
        var acao = await _livroInterface.ListarLivrosPorIdAutor(idAutor);
        return Ok(acao);
    }

    [HttpPost("CriarLivro")]
    public async Task<IActionResult> CriarLivro(LivroCriacaoDto livroCriacaoDto)
    {
        var acao = await _livroInterface.CriarLivro(livroCriacaoDto);
        return Ok(acao);
    }

    [HttpPut("EditarLivro")]
    public async Task<IActionResult> EditarLivro(LivroEdicaoDto livroEdicaoDto)
    {
        var acao = await _livroInterface.EditarLivro(livroEdicaoDto);
        return Ok(acao);
    }

    [HttpDelete("ExcluirLivro")]
    public async Task<IActionResult> ExcluirLivro(int idLivro)
    {
        var acao = await _livroInterface.ExcluirLivro(idLivro);
        return Ok(acao);
    }
}