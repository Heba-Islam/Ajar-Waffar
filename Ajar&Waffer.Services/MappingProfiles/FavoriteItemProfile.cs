using Ajar_Waffer.Domain.Entities.FavoriteItemModule;
using Ajar_Waffer.Shared.DTOs.FavoriteItemDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.MappingProfiles
{
    public class FavoriteItemProfile : Profile
    {
        public FavoriteItemProfile()
        {
            CreateMap<FavoriteItem, FavoriteItemResponse>()
            .ForMember(dest => dest.ItemId, opt => opt.MapFrom(src => src.Item.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Item.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Item.Description))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Item.Price))
            .ForMember(dest => dest.Insurance, opt => opt.MapFrom(src => src.Item.Insurance))
            .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.Item.IsAvailable))
            .ForMember(dest => dest.Condition, opt => opt.MapFrom(src => src.Item.Condition.ToString()))
            .ForMember(dest => dest.AverageRate, opt => opt.MapFrom(src => src.Item.AverageRate))
            .ForMember(dest => dest.RentUnit, opt => opt.MapFrom(src => src.Item.RentUnit))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Item.Category.Name))
            .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Item.Owner.FullName))
            .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => src.Item.Images.Select(i => i.Url).ToList()))
            .ForMember(dest => dest.AddedAt, opt => opt.MapFrom(src => src.AddedAt));
        }
    }
}
