using AutoMapper;
using BlazorBienesRaices.Models;
using BlazorBienesRaices.Models.DTO;

namespace BlazorBienesRaices.Mapper
{
    public class PerfilMapa: Profile
    {
        public PerfilMapa()
        {
            CreateMap<CategoriaDTO, Categoria>();
            CreateMap<Categoria, CategoriaDTO>();
            CreateMap<Propiedad, PropiedadDTO>().ReverseMap();
            CreateMap<Categoria, DropDownCategoriaDTO>().ReverseMap();
            CreateMap<ImagenPropiedad, ImagenPropiedadDTO>().ReverseMap();
        }
    }
}
 