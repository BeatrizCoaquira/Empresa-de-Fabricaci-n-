using AutoMapper;
using S5Fabrica.DTOs;
using S5Fabrica.Models;

namespace S5Fabrica.Services
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Producto mappings
            CreateMap<Producto, ProductoDto>();
            CreateMap<CreateProductoDto, Producto>();
            CreateMap<UpdateProductoDto, Producto>();

            // Proveedor mappings
            CreateMap<Proveedor, ProveedorDto>();
            CreateMap<CreateProveedorDto, Proveedor>();
            CreateMap<UpdateProveedorDto, Proveedor>();

            // Produccion mappings
            CreateMap<Produccion, ProduccionDto>()
                .ForMember(dest => dest.NombreProducto, opt => opt.MapFrom(src => src.IdProductoNavigation.NombreProducto));
            CreateMap<CreateProduccionDto, Produccion>();
            CreateMap<UpdateProduccionDto, Produccion>();
        }
    }
}
