using API_Escritores.Dto.Livro;
using API_Escritores.Models;

namespace API_Escritores.Services.Livro;

public interface ILivroInterface
{
    public Task<ResponseModel<List<LivroModel>>> ListarLivros();
    public Task<ResponseModel<LivroModel>> ListarLivrosPorId(int idLivro);
    public Task<ResponseModel<List<LivroModel>>> ListarLivrosPorIdAutor(int idAutor);
    public Task<ResponseModel<List<LivroModel>>> CriarLivro(LivroCriacaoDto livroCriacaoDto);
    public Task<ResponseModel<List<LivroModel>>> EditarLivro(LivroEdicaoDto livroEdicaoDto);
    public Task<ResponseModel<List<LivroModel>>> ExcluirLivro(int livroId);
}
