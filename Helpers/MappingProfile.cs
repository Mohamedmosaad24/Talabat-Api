using AutoMapper;
using Talabat.Dtos;
using Talabat.Models;

namespace Talabat.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, Productdto>().ReverseMap();
            CreateMap<Category, Categorydto>().ReverseMap();
        }
    }
  }
