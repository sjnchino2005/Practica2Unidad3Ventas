using AutoMapper;

namespace Practica2Unidad3Ventas.PerfilesAutomapper
{
    public class PerfilCategoria : Profile
    {
        public PerfilCategoria()
        {
            CreateMap<Practica2Unidad3Ventas.Models.Categorium, ViewModels.CategoriaViewModels>();
            CreateMap<ViewModels.CategoriaViewModels, Practica2Unidad3Ventas.Models.Categorium>();

        }
    }
}
