using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.Shared.DTOs.RentalRequestDTOs;
using AutoMapper;
using Microsoft.AspNetCore.Routing.Constraints;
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
                .ForMember(nameof(RentalRequestDetailsDTO.RentalRequestId),
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(nameof(RentalRequestDetailsDTO.ItemImages),
                    opt => opt.MapFrom(src => src.Item.Images.Select(i => i.Url)))
                .ForMember(nameof(RentalRequestDetailsDTO.ItemId),
                    opt => opt.MapFrom(src => src.Item.Id))
                .ForMember(nameof(RentalRequestDetailsDTO.ItemCondition),
                    opt => opt.MapFrom(src => src.Item.Condition.ToString()))
                .ForMember(nameof(RentalRequestDetailsDTO.ItemName),
                    opt => opt.MapFrom(src => src.Item.Name))
                .ForMember(nameof(RentalRequestDetailsDTO.ItemRate),
                    opt => opt.MapFrom(src => src.Item.AverageRate))
                .ForMember(nameof(RentalRequestDetailsDTO.FromDate),
                    opt => opt.MapFrom(src => src.StartDate))
                .ForMember(nameof(RentalRequestDetailsDTO.ToDate),
                    opt => opt.MapFrom(src => src.EndDate))
                .ForMember(nameof(RentalRequestDetailsDTO.RenteeName),
                    opt => opt.MapFrom(src => src.Rentee.FullName))
                .ForMember(nameof(RentalRequestDetailsDTO.Governorate),
                    opt => opt.MapFrom(src =>
                        src.Rentee.Address != null ? src.Rentee.Address.Governorate : null))
                .ForMember(nameof(RentalRequestDetailsDTO.City),
                    opt => opt.MapFrom(src =>
                        src.Rentee.Address != null ? src.Rentee.Address.City : null))
                .ForMember(nameof(RentalRequestDetailsDTO.Street),
                    opt => opt.MapFrom(src =>
                        src.Rentee.Address != null ? src.Rentee.Address.Street : null))
                .ForMember(nameof(RentalRequestDetailsDTO.PhoneNumber),
                    opt => opt.MapFrom(src => src.Rentee.PhoneNumber))
                .ForMember(nameof(RentalRequestDetailsDTO.Email),
                    opt => opt.MapFrom(src => src.Rentee.Email))
                .ForMember(nameof(RentalRequestDetailsDTO.Price),
                    opt => opt.MapFrom(src => src.Item.Price))
                .ForMember(nameof(RentalRequestDetailsDTO.Insurance),
                    opt => opt.MapFrom(src => src.Item.Insurance))
                .ForMember(nameof(RentalRequestDetailsDTO.RentUnit),
                    opt => opt.MapFrom(src => src.Item.RentUnit))
                .ForMember(nameof(RentalRequestDetailsDTO.TotalPrice),
                    opt => opt.MapFrom(src => src.TotalPrice))
                .ForMember(nameof(RentalRequestDetailsDTO.RenteeId),
                    opt => opt.MapFrom(src => src.RenteeId))
                .ForMember(nameof(RentalRequestDetailsDTO.OwnerId),
                    opt => opt.MapFrom(src => src.Item.Owner.Id))
                .ForMember(nameof(RentalRequestDetailsDTO.OwnerName),
                    opt => opt.MapFrom(src => src.Item.Owner.FullName))
                .ForMember(nameof(RentalRequestDetailsDTO.Status),
                    opt => opt.MapFrom(src => src.rentalRequestStatus.ToString()));



            CreateMap<RentalRequest, OwnerRequestSummaryDTO>()
                .ForMember(nameof(OwnerRequestSummaryDTO.RequestId),
                opt => opt.MapFrom(src => src.Id))
                .ForMember(nameof(OwnerRequestSummaryDTO.ItemImages),
                    opt => opt.MapFrom(src => src.Item.Images.Select(i => i.Url)))
                .ForMember(nameof(OwnerRequestSummaryDTO.ItemId),
                    opt => opt.MapFrom(src => src.Item.Id))
                .ForMember(nameof(OwnerRequestSummaryDTO.ItemCondition),
                    opt => opt.MapFrom(src => src.Item.Condition.ToString()))
                .ForMember(nameof(OwnerRequestSummaryDTO.ItemName),
                    opt => opt.MapFrom(src => src.Item.Name))
                .ForMember(nameof(OwnerRequestSummaryDTO.AvrageRate),
                    opt => opt.MapFrom(src => src.Item.AverageRate))
                .ForMember(nameof(OwnerRequestSummaryDTO.RenteeName),
                    opt => opt.MapFrom(src => src.Rentee.FullName))
                .ForMember(nameof(OwnerRequestSummaryDTO.Governorate),
                    opt => opt.MapFrom(src =>
                        src.Rentee.Address != null ? src.Rentee.Address.Governorate : null))
                .ForMember(nameof(OwnerRequestSummaryDTO.City),
                    opt => opt.MapFrom(src =>
                        src.Rentee.Address != null ? src.Rentee.Address.City : null))
                .ForMember(nameof(OwnerRequestSummaryDTO.Street),
                    opt => opt.MapFrom(src =>
                        src.Rentee.Address != null ? src.Rentee.Address.Street : null))
                .ForMember(nameof(OwnerRequestSummaryDTO.PhoneNumber),
                    opt => opt.MapFrom(src => src.Rentee.PhoneNumber))
                .ForMember(nameof(OwnerRequestSummaryDTO.Email),
                    opt => opt.MapFrom(src => src.Rentee.Email))
                .ForMember(nameof(OwnerRequestSummaryDTO.Price),
                    opt => opt.MapFrom(src => src.Item.Price))
                .ForMember(nameof(OwnerRequestSummaryDTO.Insurance),
                    opt => opt.MapFrom(src => src.Item.Insurance))
                .ForMember(nameof(OwnerRequestSummaryDTO.RentUnit),
                    opt => opt.MapFrom(src => src.Item.RentUnit))
                .ForMember(nameof(OwnerRequestSummaryDTO.RenteeId),
                    opt => opt.MapFrom(src => src.Rentee.Id))
                .ForMember(nameof(OwnerRequestSummaryDTO.FromDate),
                    opt => opt.MapFrom(src => src.StartDate))
                .ForMember(nameof(OwnerRequestSummaryDTO.ToDate),
                    opt => opt.MapFrom(src => src.EndDate))
                .ForMember(nameof(OwnerRequestSummaryDTO.TotalPrice),
                    opt => opt.MapFrom(src => src.TotalPrice))
                .ForMember(nameof(OwnerRequestSummaryDTO.TimeLeftInDays),
                    opt => opt.MapFrom(src =>
                        src.rentalRequestStatus == RequestStatus.Approved
                            ? (int?)(src.EndDate.DayNumber - DateOnly.FromDateTime(DateTime.UtcNow).DayNumber)
                            : null))
                .ForMember(nameof(RentalRequestSummaryDTO.Status),
                    opt => opt.MapFrom(src => src.rentalRequestStatus));




            CreateMap<RentalRequest, RentalRequestSummaryDTO>()
                 .ForMember(nameof(RentalRequestSummaryDTO.RequestId),
                opt => opt.MapFrom(src => src.Id))
                .ForMember(nameof(RentalRequestSummaryDTO.ItemImages),
                    opt => opt.MapFrom(src => src.Item.Images.Select(i => i.Url)))
                .ForMember(nameof(RentalRequestSummaryDTO.ItemId),
                    opt => opt.MapFrom(src => src.Item.Id))
                .ForMember(nameof(RentalRequestSummaryDTO.ItemCondition),
                    opt => opt.MapFrom(src => src.Item.Condition.ToString()))
                .ForMember(nameof(RentalRequestSummaryDTO.ItemName),
                    opt => opt.MapFrom(src => src.Item.Name))
                .ForMember(nameof(RentalRequestSummaryDTO.AvrageRate),
                    opt => opt.MapFrom(src => src.Item.AverageRate))
                .ForMember(nameof(RentalRequestSummaryDTO.OwnerName),
                    opt => opt.MapFrom(src => src.Item.Owner.FullName))
                .ForMember(nameof(RentalRequestSummaryDTO.OwnerId),
                    opt => opt.MapFrom(src => src.Item.Owner.Id))
                .ForMember(nameof(RentalRequestSummaryDTO.Governorate),
                    opt => opt.MapFrom(src =>
                        src.Item.Owner.Address != null ? src.Item.Owner.Address.Governorate : null))
                .ForMember(nameof(RentalRequestSummaryDTO.City),
                    opt => opt.MapFrom(src =>
                        src.Item.Owner.Address != null ? src.Item.Owner.Address.City : null))
                .ForMember(nameof(RentalRequestSummaryDTO.Street),
                    opt => opt.MapFrom(src =>
                        src.Item.Owner.Address != null ? src.Item.Owner.Address.Street : null))
                .ForMember(nameof(RentalRequestSummaryDTO.PhoneNumber),
                    opt => opt.MapFrom(src => src.Item.Owner.PhoneNumber))
                .ForMember(nameof(RentalRequestSummaryDTO.Email),
                    opt => opt.MapFrom(src => src.Item.Owner.Email))
                .ForMember(nameof(RentalRequestSummaryDTO.Price),
                    opt => opt.MapFrom(src => src.Item.Price))
                .ForMember(nameof(RentalRequestSummaryDTO.Insurance),
                    opt => opt.MapFrom(src => src.Item.Insurance))
                .ForMember(nameof(RentalRequestSummaryDTO.RentUnit),
                    opt => opt.MapFrom(src => src.Item.RentUnit))
                .ForMember(nameof(RentalRequestSummaryDTO.FromDate),
                    opt => opt.MapFrom(src => src.StartDate))
                .ForMember(nameof(RentalRequestSummaryDTO.ToDate),
                    opt => opt.MapFrom(src => src.EndDate))
                .ForMember(nameof(RentalRequestSummaryDTO.TotalPrice),
                    opt => opt.MapFrom(src => src.TotalPrice))
                .ForMember(nameof(RentalRequestSummaryDTO.TimeLeftInDays),
                    opt => opt.MapFrom(src =>
                        src.rentalRequestStatus == RequestStatus.Approved
                            ? (int?)(src.EndDate.DayNumber - DateOnly.FromDateTime(DateTime.UtcNow).DayNumber)
                            : null))
                .ForMember(nameof(RentalRequestSummaryDTO.Status),
                    opt => opt.MapFrom(src => src.rentalRequestStatus));
                    }

    }
}
