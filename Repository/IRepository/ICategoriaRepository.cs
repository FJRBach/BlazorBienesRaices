using BlazorBienesRaices.Models.DTO;

namespace BlazorBienesRaices.Repository.IRepository
{
    public interface ICategoriaRepository
    {
        public Task<IEnumerable<CategoriaDTO>> GetAllCategorias();
        public Task<CategoriaDTO> GetCategoria(int categoriaId);

        public Task<CategoriaDTO> CrearCategoria(CategoriaDTO categoriaDTO);

        public Task<CategoriaDTO> ActualizarCategoria(int categoriaId, CategoriaDTO categoriaDTO);

        public Task<CategoriaDTO> ExisteCategoria(string nombreCategoria);

       public Task<int> BorrarCategoria(int categoriaId);

        public Task<IEnumerable<DropDownCategoriaDTO>> GetDropDownCategoria();
    }
}
