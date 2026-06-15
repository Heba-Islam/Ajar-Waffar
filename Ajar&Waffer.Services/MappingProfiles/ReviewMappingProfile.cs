using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.Shared.DTOs.ReviewDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.MappingProfiles
{
    public class ReviewMappingProfile:Profile
    {
        public ReviewMappingProfile()
        {
            CreateMap<Review, ReviewResponseDTO>()
                .ForMember(d => d.ReviewType,
                    o => o.MapFrom(s => (ReviewType)s.ReviewType))  // cast هنا
                .ForMember(d => d.AuthorName,
                    o => o.MapFrom(s => s.Author.FullName))
                .ForMember(d => d.AuthorImageUrl,
                    o => o.MapFrom(s => s.Author.ImageUrl))
                .ForMember(d => d.ReviewedUserName,
                    o => o.MapFrom(s => s.ReviewedUser != null ? s.ReviewedUser.FullName : null));
        }
    }
}
