using Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICategoriaRepository
{
    Task<IEnumerable<Categoria>> GetAllCategoriasAsync();
    Task<Categoria> AddCategoriaAsync(Categoria categoria);
    Task UpdateCategoriaAsync(Categoria categoria);
    Task DeleteCategoriaAsync(int id);
}