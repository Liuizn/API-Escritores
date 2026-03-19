using API_Escritores.Data;
using API_Escritores.Dto.Livro;
using API_Escritores.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Escritores.Services.Livro;

public class LivroService : ILivroInterface
{
    private readonly AppDbContext _context;

    public LivroService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ResponseModel<List<LivroModel>>> ListarLivros()
    {
        ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();

        var livros = await _context.Livros
            .Include(l => l.Autor)
            .ToListAsync();

        resposta.Dados = livros;
        resposta.Mensagem = "Livros listados com sucesso.";

        return resposta;
    }

    public async Task<ResponseModel<LivroModel>> ListarLivrosPorId(int livroId)
    {
        ResponseModel<LivroModel> resposta = new ResponseModel<LivroModel>();

        try
        {
            var livro = await _context.Livros
                .Include(l => l.Autor)
                .FirstOrDefaultAsync(l => l.Id == livroId);

            if (livro == null)
            {
                resposta.Mensagem = "Livro não encontrado.";
                return resposta;
            }

            resposta.Dados = livro;
            resposta.Mensagem = "Livro encontrado com sucesso.";

            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = $"Ocorreu um erro ao listar o livro: {ex.Message}";
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> ListarLivrosPorIdAutor(int idAutor)
    {
        ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();

        try
        {
            var livro = await _context.Livros
                .Include(l => l.Autor)
                .Where(l => l.Autor.Id == idAutor).ToListAsync();

            if (livro == null)
            {
                resposta.Mensagem = "Livro(s) não localizados";
                return resposta;
            }

            resposta.Dados = livro;
            resposta.Mensagem = "Livro(s) localizados com sucesso.";

            return resposta;
        }
        catch (Exception ex)
        {
            resposta.Mensagem = $"Ocorreu um erro ao listar os livro(s): {ex.Message}";
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> CriarLivro(LivroCriacaoDto livroCriacaoDto)
    {
        ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();

        try
        {
            var autor = await _context.Autores
                .FirstOrDefaultAsync(a => a.Id == livroCriacaoDto.Autor.Id);

            if (autor == null)
            {
                resposta.Mensagem = "Autor não encontrado.";
                return resposta;
            }

            var livro = new LivroModel
            {
                Titulo = livroCriacaoDto.Titulo,
                Autor = autor
            };

            _context.Add(livro);

            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Livros
                .Include(l => l.Autor)
                .ToListAsync();
            
            resposta.Mensagem = "Livro criado com sucesso.";

            return resposta;
        }
        catch
        {
            resposta.Mensagem = "Ocorreu um erro ao excluir o livro.";
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> EditarLivro(LivroEdicaoDto livroEdicaoDto)
    {
        ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();

        try
        {
            var livro = await _context.Livros
                .Include(l => l.Autor)
                .FirstOrDefaultAsync(l => l.Id == livroEdicaoDto.Id);

            if (livro == null)
            {
                resposta.Mensagem = "Livro não encontrado.";
                return resposta;
            }

            var autor = await _context.Autores
                .FirstOrDefaultAsync(a => a.Id == livroEdicaoDto.Autor.Id);

            if (autor == null)
            {
                resposta.Mensagem = "Autor não encontrado.";
                return resposta;
            }

            livro.Titulo = livroEdicaoDto.Titulo;
            livro.Autor = autor;

            _context.Update(livro);

            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Livros
                .Include(l => l.Autor)
                .ToListAsync();

            resposta.Mensagem = "Livro criado com sucesso.";

            return resposta;
        }
        catch (Exception ex) 
        {
            resposta.Mensagem = "Ocorreu um erro ao excluir o livro.";
            resposta.Status = false;
            return resposta;
        }
    }

    public async Task<ResponseModel<List<LivroModel>>> ExcluirLivro(int livroId)
    {
        ResponseModel<List<LivroModel>> resposta = new ResponseModel<List<LivroModel>>();

        try
        {
            var livro = await _context.Livros
                .FirstOrDefaultAsync(a => a.Id == livroId);

            if (livro == null)
            {
                resposta.Mensagem = "Livro não encontrado.";
                return resposta;
            }

            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();

            resposta.Dados = await _context.Livros.ToListAsync();
            resposta.Mensagem = "Livro excluído.";

            return resposta;
        }
        catch
        {
            resposta.Mensagem = "Ocorreu um erro ao excluir o livro.";
            resposta.Status = false;
            return resposta;
        }
    }
}
