using Ajar_Waffer.Domain.Entities.NotificationModule;
using Ajar_Waffer.Shared.DTOs.NotificationDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.MappingProfiles
{
    public class NotificationProfile : Profile
    {
        public NotificationProfile()
        {
            CreateMap<UserNotification, NotificationResponseDto>();
        }
    }
}
