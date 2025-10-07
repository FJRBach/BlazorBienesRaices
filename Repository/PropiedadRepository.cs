

using AutoMapper;
using BlazorBienesRaices.Data;
using BlazorBienesRaices.Models;
using BlazorBienesRaices.Models.DTO;
using BlazorBienesRaices.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace BlazorBienesRaices.Repository
{
    public class PropiedadRepository : IPropiedadRepository
    {
        private readonly ApplicationDbContext _bd;
        private readonly IMapper _mapper;
        public PropiedadRepository(ApplicationDbContext bd, IMapper mapper)
        {
            _bd = bd;
            _mapper = mapper;
        }

        public async Task<PropiedadDTO> ActualizarPropiedad(int propiedadId, PropiedadDTO propiedadDTO)
        {
            try
            {
                if (propiedadId == propiedadDTO.Id)
                {
                    Propiedad propiedad = await _bd.Propiedad.FindAsync(propiedadId);
                    Propiedad prop = _mapper.Map<PropiedadDTO, Propiedad>(propiedadDTO, propiedad);
                    prop.FechaActualizacion = DateTime.Now;
                    var propiedadActualizada = _bd.Propiedad.Update(prop);
                    await _bd.SaveChangesAsync();
                    return _mapper.Map<Propiedad, PropiedadDTO>(propiedadActualizada.Entity);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<int> BorrarPropiedad(int propiedadId)
        {
            var propiedad = await _bd.Propiedad.FindAsync(propiedadId);
            if (propiedad == null)
            {
                _bd.Propiedad.Remove(propiedad);
                return await _bd.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<PropiedadDTO> CrearPropiedad(PropiedadDTO propiedadDTO)
        {
            Propiedad propiedad = _mapper.Map<PropiedadDTO, Propiedad>(propiedadDTO);
            propiedad.FechaCreacion = DateTime.Now;
            var propiedadAgregada = await _bd.Propiedad.AddAsync(propiedad);
            await _bd.SaveChangesAsync();
            return _mapper.Map<Propiedad, PropiedadDTO>(propiedadAgregada.Entity);
        }

        public async Task<PropiedadDTO> ExistePropiedad(string nombrePropiedad)
        {
            try
            {
                PropiedadDTO propiedadDTO =
                    _mapper.Map<Propiedad, PropiedadDTO>(await _bd.Propiedad.FirstOrDefaultAsync(propiedadDTO => propiedadDTO.Nombre.ToLower() == nombrePropiedad.ToLower()));
                return (propiedadDTO);

            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<IEnumerable<PropiedadDTO>> GetAllPropiedades()
        {
            // VERSION 1. Sin pasar lista con relaciones
            //try
            //{
            //    IEnumerable<PropiedadDTO> propiedadesDTO =
            //        _mapper.Map<IEnumerable<Propiedad>, IEnumerable<PropiedadDTO>>(_bd.Propiedad);
            //    return (propiedadesDTO);
            //}
            //catch (Exception ex)
            //{

            //    return null;
            //}

            //VERSION 2 (Permite enviar la lista de img a la relación)
            try
            {
                IEnumerable<PropiedadDTO> propiedadDTO = 
                    _mapper.Map<IEnumerable<Propiedad>, IEnumerable<PropiedadDTO>>
                    (_bd.Propiedad.Include(x => x.ImagenPropiedad).Include(c => c.Categoria));
                return propiedadDTO;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public async Task<PropiedadDTO> GetPropiedad(int propiedadId)
        {
            try
            {
                PropiedadDTO propiedadDTO =
                    _mapper.Map<Propiedad, PropiedadDTO>(await _bd.Propiedad.FirstOrDefaultAsync(p => p.Id == propiedadId));
                return (propiedadDTO);

            }
            catch (Exception ex)
            {

                return null;
            }
        }
    }
}
