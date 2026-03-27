using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule.Enums;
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
                .ForCtorParam(nameof(ItemResponseDTO.CategoryName),
                    opt => opt.MapFrom(src => src.Category.Name))
                .ForCtorParam(nameof(ItemResponseDTO.OwnerName),
                    opt => opt.MapFrom(src => src.Owner.FullName))
                .ForCtorParam(nameof(ItemResponseDTO.OwnerPictureUrl),
                    opt => opt.MapFrom(src => src.Owner.ImageUrl))
                .ForCtorParam(nameof(ItemResponseDTO.City),
                    opt => opt.MapFrom(src => src.Owner.Address != null? src.Owner.Address.City : null))
                .ForCtorParam(nameof(ItemResponseDTO.Condition),
                    opt => opt.MapFrom(src => src.Condition.ToString()))
                .ForCtorParam(nameof(ItemResponseDTO.RentUnit),
                    opt => opt.MapFrom(src => src.RentUnit.ToString()))
                .ForCtorParam(nameof(ItemResponseDTO.ItemImages),
                    opt => opt.MapFrom(src => src.Images.Select(img => img.Url)));

            CreateMap<AddItemDTO, Item>()
                .ForMember(dest => dest.Condition,
                    opt => opt.MapFrom(src => Enum.Parse<ItemCondition>(src.Condition)))
                .ForMember(dest => dest.RentUnit,
                    opt => opt.MapFrom(src => Enum.Parse<RentUnit>(src.RentUnit)))
                    .ForMember(dest => dest.Images, opt => opt.Ignore())       
                .ForMember(dest => dest.OwnerId, opt => opt.Ignore())
                .ForMember(dest => dest.AverageRate, opt => opt.Ignore())
                .ForMember(dest => dest.Reviews, opt => opt.Ignore());

            CreateMap<UpdateItemDTO, Item>()
                .ForMember(dest => dest.Condition,
                    opt => opt.MapFrom(src => Enum.Parse<ItemCondition>(src.Condition)))
                .ForMember(dest => dest.RentUnit,
                    opt => opt.MapFrom(src => Enum.Parse<RentUnit>(src.RentUnit)))
                .ForMember(dest => dest.Price, opt => opt.Condition(src => src.Price > 0))
                .ForMember(dest => dest.Insurance, opt => opt.Condition(src => src.Insurance > 0))
                .ForMember(dest => dest.OwnerId, opt => opt.Ignore())
                .ForMember(dest => dest.AverageRate, opt => opt.Ignore())
                .ForMember(dest => dest.Reviews, opt => opt.Ignore());

        }
    }
}
