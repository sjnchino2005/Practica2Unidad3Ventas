using AutoMapper;

namespace Practica2Unidad3Ventas.PerfilesAutomapper
{
    public class PerfilArticulo : Profile
    {
        public PerfilArticulo()
        {
            CreateMap<Practica2Unidad3Ventas.Models.Articulo, ViewModels.ArticuloViewModels>()
            .ForMember(x => x.NombreCategoria, y => y.MapFrom(z => z.IdcategoriaNavigation.Nombre));
            CreateMap<ViewModels.ArticuloViewModels, Practica2Unidad3Ventas.Models.Articulo>();
            //CreateMap<ViewModels.ArticuloViewModels, Practica2Unidad3Ventas.Models.Articulo>();

        }
}   }
