using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ProductManagement.Web.DTOs;
using ProductManagement.Web.Models;

namespace ProductManagement.Web.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ProductCreateDto, Product>();
            CreateMap<ProductUpdateDto, Product>();
            
            CreateMap<Product, ProductUpdateDto>();
        }
    }
}