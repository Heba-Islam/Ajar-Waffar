//using Ajar_Waffer.Domain.Interfaces;
//using AutoMapper;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Ajar_Waffer.Services.Mapping
//{
//    public class ImageUrlResolver<TSource, TDestination> : IValueResolver<TSource, TDestination, string?> where TSource : IHasImage
//    {
//        private readonly IConfiguration _configuration;

//        public ImageUrlResolver(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }
//        public string? Resolve(TSource source, TDestination destination, string? destMember, ResolutionContext context)
//        {
//            if(source is null)
//                return null;
//            if (source.ImageUrl is null)
//                return null;

//            if (source.ImageUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
//                return source.ImageUrl;
//            var folder = context.Items["Folder"]?.ToString() ?? "images";

//            return $"{_configuration["Urls:BaseUrl"]}{folder}/{source.ImageUrl}";
//        }
//    }
//}
