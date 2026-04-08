using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule.Enums;
using Ajar_Waffer.Shared.DTOs.CategoryDTOs;
using Ajar_Waffer.Shared.DTOs.ItemDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.MappingProfiles
{
    public class ItemMappingProfile : Profile
    {
        public ItemMappingProfile()
        {
            CreateMap<Item, ItemResponseDTO>()
                .ForMember(nameof(ItemResponseDTO.CategoryName),
                    opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(nameof(ItemResponseDTO.OwnerName),
                    opt => opt.MapFrom(src => src.Owner.FullName))
                .ForMember(nameof(ItemResponseDTO.OwnerPictureUrl),
                    opt => opt.MapFrom(src => src.Owner.ImageUrl))
                .ForMember(nameof(ItemResponseDTO.OwnerId),
                    opt => opt.MapFrom(src => src.Owner.Id))
              .ForMember(dest => dest.Governorate,
    opt => opt.MapFrom(src =>
        src.Owner != null && src.Owner.Address != null
            ? src.Owner.Address.Governorate
            : null))
                .ForMember(nameof(ItemResponseDTO.Condition),
                    opt => opt.MapFrom(src => src.Condition.ToString()))
                .ForMember(nameof(ItemResponseDTO.RentUnit),
                    opt => opt.MapFrom(src => src.RentUnit.ToString()))
                .ForMember(nameof(ItemResponseDTO.ItemImages),
                    opt => opt.MapFrom(src => src.Images.Select(img => img.Url)));

            CreateMap<AddItemDTO, Item>()
               .ForMember(dest => dest.Condition, opt => opt.Ignore())
               .ForMember(dest => dest.RentUnit, opt => opt.Ignore())
               .ForMember(dest => dest.Images, opt => opt.Ignore())
               .ForMember(dest => dest.OwnerId, opt => opt.Ignore())
               .ForMember(dest => dest.CategoryId, opt => opt.Ignore())
               .ForMember(dest => dest.AverageRate, opt => opt.Ignore())
               .ForMember(dest => dest.Reviews, opt => opt.Ignore())
               .ForMember(nameof(Item.OwnerId),
                    opt => opt.MapFrom(src => src.OwnerId));
               

            CreateMap<Category, CategoryResponseDTO>()
              .ForMember(nameof(CategoryResponseDTO.Id), opt => opt.MapFrom(src => src.Id))
              .ForMember(nameof(CategoryResponseDTO.Name), opt => opt.MapFrom(src => src.Name));
        }
    }
}
