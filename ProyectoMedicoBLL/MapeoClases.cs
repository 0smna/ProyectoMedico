using System;
using AutoMapper;
using ProyectoMedicoDAL.Entidades;
using ProyectoMedicoBLL.Dtos;

namespace ProyectoMedicoBLL
{
    public class MapeoClases : Profile
    {
        public MapeoClases()
        {
            // 🔹 Producto
            CreateMap<Producto, ProductoDto>()
                .ReverseMap()
                .ForMember(dest => dest.Categoria, opt => opt.Ignore());
            // 👈 Çok önemli: navigation property ignore

            // 🔹 Categoria
            CreateMap<Categoria, CategoriaDto>()
                .ReverseMap()
                .ForMember(dest => dest.Productos, opt => opt.Ignore());
            // 👈 Eğer Categoria içinde ICollection<Producto> varsa
        }
    }
}