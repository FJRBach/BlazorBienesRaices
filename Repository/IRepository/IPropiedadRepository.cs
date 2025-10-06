using BlazorBienesRaices.Models.DTO;

namespace BlazorBienesRaices.Repository.IRepository
{
    public interface IPropiedadRepository
    {
        public Task<IEnumerable<PropiedadDTO>> GetAllPropiedades();
        public Task<PropiedadDTO> GetPropiedad(int categoriaId);

        public Task<PropiedadDTO> CrearPropiedad(PropiedadDTO categoriaDTO);

        public Task<PropiedadDTO> ActualizarPropiedad(int categoriaId, PropiedadDTO categoriaDTO);

        public Task<PropiedadDTO> ExistePropiedad(string nombrePropiedad);

        public Task<int> BorrarPropiedad(int categoriaId);

    }
}
