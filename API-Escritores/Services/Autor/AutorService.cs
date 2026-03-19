using API_Escritores.Data;
using API_Escritores.Dto.Autor;
using API_Escritores.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Escritores.Services.Autor;

public class AutorService : IAutorInterface
{
    public readonly AppDbContext _context;

    public AutorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ResponseModel<AutorModel>> BuscarAutorPorId(int idAutor)
    {
        ResponseModel<AutorModel> resposta = new ResponseModel<AutorModel>();

        try
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(a => a.Id == idAutor);

            if (autor == null)
            {
                resposta.Mensagem = "Autor não encontrado.";
                return resposta;
            }
            
            resposta.Dados = autor;
            resposta.Mensagem = "Autor localizado.";
            
            return resposta;
        }
        catch
        {
            resposta.Mensagem = "Ocorreu um erro ao buscar o autor.";
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<AutorModel>> BuscarAutorPorIdLivro(int idLivro)
    {
        ResponseModel<AutorModel> resposta = new ResponseModel<AutorModel>();

        try
        {
            var livro = await _context.Livros
                .Include(a => a.Autor)
                .FirstOrDefaultAsync(l => l.Id == idLivro);

            if (livro == null)
            {
                resposta.Mensagem = "Nenhum registro localizado.";
                return resposta;
            }

            resposta.Dados = livro.Autor;
            resposta.Mensagem = "Autor localizado.";

            return resposta;
        }
        catch
        {
            resposta.Mensagem = "Ocorreu um erro ao buscar o autor.";
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<AutorModel>>> CriarAutor(AutorCriacaoDto autorCriacaoDto)
    {
        ResponseModel<List<AutorModel>> resposta = new ResponseModel<List<AutorModel>>();

        try
        {
            AutorModel autor = new AutorModel()
            {
                Nome = autorCriacaoDto.Nome,
                SobreNome = autorCriacaoDto.Sobrenome
            };

            _context.Autores.Add(autor);

            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Autores.ToListAsync();
            resposta.Mensagem = "Autor criado com sucesso.";

            return resposta;
        }
        catch(Exception ex)
        {
            resposta.Mensagem = "Ocorreu um erro ao buscar o autor.";
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<AutorModel>>> EditarAutor(AutorEdicaoDto autorEdicaoDto)
    {
        ResponseModel<List<AutorModel>> resposta = new ResponseModel<List<AutorModel>>();

        try
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(a => a.Id == autorEdicaoDto.Id);

            if (autor == null)
            {
                resposta.Mensagem = "Autor não encontrado.";
                return resposta;
            }

            autor.Nome = autorEdicaoDto.Nome;
            autor.SobreNome = autorEdicaoDto.Sobrenome;

            _context.Update(autor);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Autores.ToListAsync();
            resposta.Mensagem = "Autor editado com sucesso.";

            return resposta;
        }
        catch
        {
            resposta.Mensagem = "Ocorreu um erro ao editar o autor.";
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<AutorModel>>> ExcluirAutor(int idAutor)
    {
        ResponseModel<List<AutorModel>> resposta = new ResponseModel<List<AutorModel>>();

        try
        {
            var autor = await _context.Autores
                .FirstOrDefaultAsync(a => a.Id == idAutor);

            if (autor == null)
            {
                resposta.Mensagem = "Autor não encontrado.";
                return resposta;
            }

            _context.Autores.Remove(autor);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Autores.ToListAsync();
            resposta.Mensagem = "Autor excluído.";

            return resposta;
        }
        catch
        {
            resposta.Mensagem = "Ocorreu um erro ao excluir o autor.";
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<AutorModel>>> ListarAutores()
    {
        ResponseModel<List<AutorModel>> resposta = new ResponseModel<List<AutorModel>>();

        try
        {
            var autores = await _context.Autores.ToListAsync();

            resposta.Dados = autores;
            resposta.Mensagem = "Autores listados com sucesso.";

            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = $"Ocorreu um erro ao listar os autores: {ex.Message}";
            resposta.Status = false;

            return resposta;
        }
    }
}
