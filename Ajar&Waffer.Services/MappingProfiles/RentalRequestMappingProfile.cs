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

            CreateMap<RentalRequest, OwnerRequestSummaryDTO>()
    .ForCtorParam(nameof(OwnerRequestSummaryDTO.ItemImages),
        opt => opt.MapFrom(src => src.Item.Images.Select(i => i.Url)))
    .ForCtorParam(nameof(OwnerRequestSummaryDTO.ItemName),
        opt => opt.MapFrom(src => src.Item.Name))
    .ForCtorParam(nameof(OwnerRequestSummaryDTO.Name),
        opt => opt.MapFrom(src => src.Rentee.FullName))
    .ForCtorParam(nameof(OwnerRequestSummaryDTO.FromDate),
        opt => opt.MapFrom(src => src.StartDate))
    .ForCtorParam(nameof(OwnerRequestSummaryDTO.ToDate),
        opt => opt.MapFrom(src => src.EndDate))
    .ForCtorParam(nameof(OwnerRequestSummaryDTO.TotalPrice),
        opt => opt.MapFrom(src => src.TotalPrice))
    .ForCtorParam(nameof(OwnerRequestSummaryDTO.TimeLeftInDays),
        opt => opt.MapFrom(src =>
            src.rentalRequestStatus == RequestStatus.Approved
                ? (int?)(src.EndDate.DayNumber - DateOnly.FromDateTime(DateTime.UtcNow).DayNumber)
                : null));

            CreateMap<RentalRequest, RentalRequestSummaryDTO>()
    .ForCtorParam(nameof(RentalRequestSummaryDTO.ItemImages),
        opt => opt.MapFrom(src => src.Item.Images.Select(i => i.Url)))
    .ForCtorParam(nameof(RentalRequestSummaryDTO.ItemName),
        opt => opt.MapFrom(src => src.Item.Name))
    .ForCtorParam(nameof(RentalRequestSummaryDTO.Name),
        opt => opt.MapFrom(src => src.Item.Owner.FullName))   // ← owner's name
    .ForCtorParam(nameof(RentalRequestSummaryDTO.FromDate),
        opt => opt.MapFrom(src => src.StartDate))
    .ForCtorParam(nameof(RentalRequestSummaryDTO.ToDate),
        opt => opt.MapFrom(src => src.EndDate))
    .ForCtorParam(nameof(RentalRequestSummaryDTO.TotalPrice),
        opt => opt.MapFrom(src => src.TotalPrice))
    .ForCtorParam(nameof(RentalRequestSummaryDTO.TimeLeftInDays),
        opt => opt.MapFrom(src =>
            src.rentalRequestStatus == RequestStatus.Approved
                ? (int?)(src.EndDate.DayNumber - DateOnly.FromDateTime(DateTime.UtcNow).DayNumber)
                : null));
        }
    }
}
