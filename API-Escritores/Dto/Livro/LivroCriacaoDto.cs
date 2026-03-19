using API_Escritores.Dto.Livro.Vinculo;
using API_Escritores.Models;

namespace API_Escritores.Dto.Livro;

public class LivroCriacaoDto
{
    public string Titulo { get; set; }
    public AutorVinculoDto Autor { get; set; }
}
