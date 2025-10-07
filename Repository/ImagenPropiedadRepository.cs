

using AutoMapper;
using BlazorBienesRaices.Data;
using BlazorBienesRaices.Models;
using BlazorBienesRaices.Models.DTO;
using BlazorBienesRaices.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace BlazorBienesRaices.Repository
{
    public class ImagenPropiedadRepository : IImagenPropiedadImagenRepository
    {
        private readonly ApplicationDbContext _bd;
        private readonly IMapper _mapper;
        public ImagenPropiedadRepository(ApplicationDbContext bd, IMapper mapper)
        {
            _bd = bd;
            _mapper = mapper;
        }

        public Task<PropiedadDTO> ActualizarPropiedad(int categoriaId, PropiedadDTO categoriaDTO)
        {
            throw new NotImplementedException();
        }

        public Task<int> BorrarPropiedad(int categoriaId)
        {
            throw new NotImplementedException();
        }

        public async Task<int> BorrarPropiedadImagenId(int imagenId)
        {
            var imagen = await _bd.ImagenPropiedad.FindAsync(imagenId); 
            _bd.ImagenPropiedad.Remove(imagen);
            return await _bd.SaveChangesAsync();
        }

        public async Task<int> BorrarPropiedadImagenIdPropiedad(int propiedadId)
        {
            var listaimg = await _bd.ImagenPropiedad.Where(x => x.Id == propiedadId).ToListAsync();
            _bd.ImagenPropiedad.RemoveRange(listaimg);
            return await _bd.SaveChangesAsync();
        }

        public async Task<int> BorrarPropiedadImagenUrlImagen(string imagenUrl)
        {
            var todasimg = await _bd.ImagenPropiedad.FirstOrDefaultAsync(
                x => x.UrlImagenPropiedad.ToLower() == imagenUrl.ToLower());
            if (todasimg == null)
            {
                return 0;
            }
            _bd.ImagenPropiedad.Remove(todasimg);
            return await _bd.SaveChangesAsync();
        }

        public async Task<int> CrearPropiedadImagen(ImagenPropiedadDTO imagenDTO)
        {
            var imagen = _mapper.Map<ImagenPropiedadDTO, ImagenPropiedad>(imagenDTO);
            await _bd.ImagenPropiedad.AddAsync(imagen);
            return await _bd.SaveChangesAsync();
        }
        public async Task<IEnumerable<ImagenPropiedadDTO>> GetImagenesPropiedad(int propiedadId)
        {
            return _mapper.Map<IEnumerable<ImagenPropiedad>, IEnumerable<ImagenPropiedadDTO>>(
                await _bd.ImagenPropiedad.Where(x => x.Id == propiedadId).ToListAsync());
        }
        //public async Task<PropiedadDTO> CrearPropiedad(PropiedadDTO categoriaDTO)
        //{
        //}

        public Task<PropiedadDTO> ExistePropiedad(string nombrePropiedad)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PropiedadDTO>> GetAllPropiedades()
        {
            throw new NotImplementedException();
        }

      

        public Task<PropiedadDTO> GetPropiedad(int categoriaId)
        {
            throw new NotImplementedException();
        }
    }
}
