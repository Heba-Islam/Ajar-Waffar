using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.Shared.DTOs.RentalRequestDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.MappingProfiles
{
    public class RentalRequestMappingProfile : Profile
    {
        public RentalRequestMappingProfile()
        {
            CreateMap<RentalRequest, RentalRequestDetailsDTO>()
                .ForCtorParam(nameof(RentalRequestDetailsDTO.ItemImages),
                    opt => opt.MapFrom(src => src.Item.Images.Select(i => i.Url)))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.ItemCondition),
                    opt => opt.MapFrom(src => src.Item.Condition.ToString()))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.ItemName),
                    opt => opt.MapFrom(src => src.Item.Name))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.ItemRate),
                    opt => opt.MapFrom(src => src.Item.AverageRate))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.FromDate),
                    opt => opt.MapFrom(src => src.StartDate))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.ToDate),
                    opt => opt.MapFrom(src => src.EndDate))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.UserName),
                    opt => opt.MapFrom(src => src.Rentee.FullName))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.Governorate),
                    opt => opt.MapFrom(src =>
                        src.Rentee.Address != null ? src.Rentee.Address.Governorate : null))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.City),
                    opt => opt.MapFrom(src =>
                        src.Rentee.Address != null ? src.Rentee.Address.City : null))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.Street),
                    opt => opt.MapFrom(src =>
                        src.Rentee.Address != null ? src.Rentee.Address.Street : null))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.PhoneNumber),
                    opt => opt.MapFrom(src => src.Rentee.PhoneNumber))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.Email),
                    opt => opt.MapFrom(src => src.Rentee.Email))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.Price),
                    opt => opt.MapFrom(src => src.Item.Price))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.Insurance),
                    opt => opt.MapFrom(src => src.Item.Insurance))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.RentUnit),
                    opt => opt.MapFrom(src => src.Item.RentUnit))
                .ForCtorParam(nameof(RentalRequestDetailsDTO.TotalPrice),
                    opt => opt.MapFrom(src => src.TotalPrice));

            CreateMap<CreateARequestDTO, RentalRequest>()
          .ForMember(dest => dest.rentalRequestStatus,
         opt => opt.MapFrom(src => RequestStatus.Pending))
     .ForMember(dest => dest.StartDate,
         opt => opt.MapFrom(src => src.FromDate))
     .ForMember(dest => dest.EndDate,
         opt => opt.MapFrom(src => src.ToDate))
     .ForMember(dest => dest.TotalPrice,
         opt => opt.MapFrom(src => src.TotalPrice))
     .ForMember(dest => dest.FullName,
         opt => opt.MapFrom(src => src.UserName))
     .ForMember(dest => dest.PhoneNumber,
         opt => opt.MapFrom(src => src.PhoneNumber))
     .ForMember(dest => dest.City,
         opt => opt.MapFrom(src => src.City))
     .ForMember(dest => dest.Street,
         opt => opt.MapFrom(src => src.Street))
     .ForMember(dest => dest.Governorate,
         opt => opt.MapFrom(src => src.Governorate))
     .ForMember(dest => dest.Email,
         opt => opt.MapFrom(src => src.Email));

            CreateMap<RentalRequest, OwnerRequestSummaryDTO>()
    .ForMember(dest => dest.ItemName,
        opt => opt.MapFrom(src => src.Item.Name))
    .ForMember(dest => dest.Name,
        opt => opt.MapFrom(src => src.Rentee.FullName))
    .ForMember(dest => dest.FromDate,
        opt => opt.MapFrom(src => src.StartDate))
    .ForMember(dest => dest.ToDate,
        opt => opt.MapFrom(src => src.EndDate))
    .ForMember(dest => dest.TotalPrice,
        opt => opt.MapFrom(src => src.TotalPrice))
    .ForMember(dest => dest.ItemImages,
        opt => opt.MapFrom(src => src.Item.Images.Select(i => i.Url)));

            CreateMap<RentalRequest, RentalRequestSummaryDTO>()
    .ForMember(dest => dest.ItemName,
        opt => opt.MapFrom(src => src.Item.Name))
    .ForMember(dest => dest.Name,
        opt => opt.MapFrom(src => src.Item.Owner.FullName))
    .ForMember(dest => dest.FromDate,
        opt => opt.MapFrom(src => src.StartDate))
    .ForMember(dest => dest.ToDate,
        opt => opt.MapFrom(src => src.EndDate))
    .ForMember(dest => dest.TotalPrice,
        opt => opt.MapFrom(src => src.TotalPrice))
    .ForMember(dest => dest.ItemImages,
        opt => opt.MapFrom(src => src.Item.Images.Select(i => i.Url)));

        }
    }
}
