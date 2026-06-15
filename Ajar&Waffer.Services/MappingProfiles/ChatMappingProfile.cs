using Ajar_Waffer.Domain.Entities.ChatModule;
using Ajar_Waffer.Domain.Entities.NotificationModule;
using Ajar_Waffer.Shared.DTOs.ChatDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.MappingProfiles
{
    public class ChatMappingProfile : Profile
    {
        public ChatMappingProfile()
        {
            // Message → MessageResponseDto
            CreateMap<Message, MessageResponseDto>()
                    .ForMember(dest => dest.SenderName,
                        opt => opt.MapFrom(src => src.Sender != null
                            ? src.Sender.UserName
                            : string.Empty))
                    .ForMember(dest => dest.Type,
                        opt => opt.MapFrom(src => (int)src.Type));

            // SendMessageDto → Message
            CreateMap<SendMessageDto, Message>()
                .ForMember(dest => dest.Type,
                    opt => opt.MapFrom(src => (MessageType)src.Type))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SentAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsRead, opt => opt.Ignore())
                .ForMember(dest => dest.Sender, opt => opt.Ignore())
                .ForMember(dest => dest.Receiver, opt => opt.Ignore())
                .ForMember(dest => dest.SenderId, opt => opt.Ignore());

            // UserLocation → LocationResponseDto
            //CreateMap<UserLocation, LocationResponseDto>()
            //        .ForMember(dest => dest.Username,
            //            opt => opt.MapFrom(src => src.User != null
            //                ? src.User.UserName
            //                : string.Empty));

            // RegisterDeviceDto → UserDevice
            CreateMap<RegisterDeviceDto, UserDevice>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.RegisteredAt, opt => opt.Ignore())
                .ForMember(dest => dest.LastSeenAt, opt => opt.Ignore());

            CreateMap<Message, ConversationSummaryDto>()
                .ForMember(dest => dest.UserId,
                    opt => opt.Ignore()) // بيتحدد في الـ service حسب الـ direction
                .ForMember(dest => dest.Username,
                    opt => opt.Ignore())
                .ForMember(dest => dest.UnreadCount,
                    opt => opt.Ignore())
                .ForMember(dest => dest.LastMessageContent,
                    opt => opt.MapFrom(src => src.Type == MessageType.Location
                        ? "شارك موقعه معك"
                        : src.Content))
                .ForMember(dest => dest.LastMessageType,
                    opt => opt.MapFrom(src => (int)src.Type))
                .ForMember(dest => dest.LastMessageAt,
                    opt => opt.MapFrom(src => src.SentAt));



        }
    }
}
