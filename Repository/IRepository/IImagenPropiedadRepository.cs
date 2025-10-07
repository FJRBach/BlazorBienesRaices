using BlazorBienesRaices.Models.DTO;

namespace BlazorBienesRaices.Repository.IRepository
{
    public interface IImagenPropiedadImagenRepository
    {
        public Task<int> CrearPropiedadImagen(ImagenPropiedadDTO imagenDTO);
        public Task<int> BorrarPropiedadImagenId(int imagenId);
        public Task<int> BorrarPropiedadImagenIdPropiedad(int propiedadId);
        public Task<int> BorrarPropiedadImagenUrlImagen(string imagenUrl);
        public Task<IEnumerable<ImagenPropiedadDTO>> GetImagenesPropiedad(int propiedadId);
    }
}
