using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices.ItemSpecification;
using Ajar_Waffer.Services.SpecificationServices.ReviewSpecifications;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.IdentityDTOs;
using Ajar_Waffer.Shared.DTOs.ItemDTOs;
using Ajar_Waffer.Shared.Helpers;
using Azure.Core;
using Domain.Entities;
using Google.Api.Gax;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Ajar_Waffer.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IFileStorageService _fileStorageService;
        private readonly IOtpRepository _otpRepository;
        private readonly IEmailService _emailService;
        private readonly IOAuthService _oAuthService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;

        public AuthenticationService(UserManager<ApplicationUser> userManager,
            IConfiguration configuration, IFileStorageService fileStorageService,
            IOtpRepository otpRepository, IEmailService emailService,
            IOAuthService oAuthService, IUnitOfWork unitOfWork, IMemoryCache cache)
        {
            _userManager = userManager;
            _configuration = configuration;
            _fileStorageService = fileStorageService;
            _otpRepository = otpRepository;
            _emailService = emailService;
            _oAuthService = oAuthService;
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<Result<AuthResponseDTO>> OAuthLoginAsync(OAuthLoginRequestDTO request)
        {
            // 1. تحقق من الـ token مع Google/Facebook
            OAuthUserInfoDTO userInfo;
            try
            {
                userInfo = await _oAuthService.ValidateAndGetUserInfoAsync(
                request.Provider, request.AccessToken);
            }
            catch (HttpRequestException ex)
            {
                return Result<AuthResponseDTO>.Failure(
                    new List<Error> { Error.Failure("INVALID_TOKEN", ex.Message, ex.Message) },
                    "التوكن غير صالح",
                    "Invalid provider token",
                    401);
            }
            catch (ArgumentException ex)
            {
                return Result<AuthResponseDTO>.Failure(
                    new List<Error> { Error.Failure("UNSUPPORTED_PROVIDER", ex.Message, ex.Message) },
                    "المزود غير مدعوم",
                    ex.Message,
                    400);
            }

            // 2. دور على ExternalLogin موجود
            var existingUser = await _userManager.Users
                .Include(u => u.ExternalLogins)
                .FirstOrDefaultAsync(u =>
                    u.ExternalLogins.Any(e =>
                        e.Provider == request.Provider &&
                        e.ProviderUserId == userInfo.ProviderUserId));

            ApplicationUser user;

            if (existingUser is not null)
            {
                // المستخدم سبق وسجل بنفس الـ provider
                user = existingUser;
            }
            else
            {
                // دور على user بنفس الـ email (ربما سجل بـ email/password قبل كده)
                var userByEmail = await _userManager.FindByEmailAsync(userInfo.Email);

                if (userByEmail is not null)
                {
                    user = userByEmail;
                }
                else
                {
                    // مستخدم جديد خالص → create
                    user = new ApplicationUser
                    {
                        UserName = userInfo.Email,
                        Email = userInfo.Email,
                        FirstName = userInfo.FirstName,
                        LastName = userInfo.LastName,
                        ImageUrl = userInfo.ImageUrl,
                        IsEmailConfirmed = true, // OAuth providers بيتحققوا من الـ email
                        EmailConfirmed = true,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    var createResult = await _userManager.CreateAsync(user);
                    if (!createResult.Succeeded)
                    {
                        var errors = createResult.Errors
                            .Select(e => Error.Failure(e.Code, e.Description, e.Description))
                            .ToList();

                        return Result<AuthResponseDTO>.Failure(
                            errors,
                            "فشل إنشاء الحساب",
                            "Failed to create user account",
                            400);
                    }
                }

                // اربط الـ ExternalLogin بالـ user
                user.ExternalLogins.Add(new ExternalLogin
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Provider = request.Provider,
                    ProviderUserId = userInfo.ProviderUserId,
                    LinkedAt = DateTime.UtcNow
                });

                await _userManager.UpdateAsync(user);
            }
            
            var userAddress = await _userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(id => id.Id == user.Id);
            var data = new AuthResponseDTO
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                City = userAddress?.Address?.City,
                street = userAddress?.Address?.Street,
                Governorate = userAddress?.Address?.Governorate,
                ImagePublicId = user.ImagePublicId,
                ImageUrl = user.ImageUrl ?? null,
                AverageRate = user.AverageRate,
                Token = await CreateTokenAsync(user),
                TokenExpirey = GetTokenExpiry()
            };
            return Result<AuthResponseDTO>.Success(
                data,
                "تم تسجيل الدخول بنجاح",
                "Login successful");
        
        }

        public async Task<Result<AuthResponseDTO>> LoginAsync(LoginDTO loginDTO)
        {
            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (user is null)
            {
                return Result<AuthResponseDTO>.Failure(
                    new List<Error> { Error.NotFound("Email", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود",
                    "User not found"
                );
            }
            if(!user.IsActive)
            {
                return Result<AuthResponseDTO>.Failure(
                    new List<Error> { Error.Unauthorized("Email", "الحساب غير نشط", "Account is inactive") },
                    "الحساب غير نشط",
                    "Account is inactive"
                );
            }
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDTO.Password);
            if (!isPasswordValid)
            {
                return Result<AuthResponseDTO>.Failure(
                    new List<Error> { Error.Unauthorized("Password", "كلمة المرور غير صحيحة", "Invalid password") },
                    "كلمة المرور غير صحيحة",
                    "Invalid password"
                );
            }
            if(!user.EmailConfirmed)
            {
                return Result<AuthResponseDTO>.Failure(
                    new List<Error> { Error.Unauthorized("Email", "يرجى تفعيل الحساب من خلال البريد الإلكتروني", "Please verify your email to activate your account") },
                    "يرجى تفعيل الحساب من خلال البريد الإلكتروني",
                    "Please verify your email to activate your account",
                    403

                );
            }
            var userAddress = await _userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(id => id.Id == user.Id);
            var data = new AuthResponseDTO
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                City = userAddress?.Address?.City,
                street = userAddress?.Address?.Street,
                Governorate = userAddress?.Address?.Governorate,
                ImagePublicId = user.ImagePublicId,
                ImageUrl = user.ImageUrl ?? null,
                AverageRate = user.AverageRate,
                Token = await CreateTokenAsync(user),
                TokenExpirey = GetTokenExpiry()
            };
            return Result<AuthResponseDTO>.Success(
                data,
                "تم تسجيل الدخول بنجاح",
                "Login successful"
            );

        }

        public async Task<Result<bool>> RegisterAsync(RegisterDTO registerDTO)
        {
            var existingUser = await _userManager.FindByEmailAsync(registerDTO.Email);

            if (existingUser != null)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.Failure("Email", "الإيميل مستخدم بالفعل", "Email already exists") },
                    "الإيميل مستخدم بالفعل",
                    "Email already exists"
                );
            }

            // إنشاء المستخدم
            var user = new ApplicationUser
            {
                UserName = registerDTO.Email,
                Email = registerDTO.Email,
                FirstName = registerDTO.FirstName,
                LastName = registerDTO.LastName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                IsEmailConfirmed = false,
                EmailConfirmed = false
            };
            

            // إنشاء الحساب
            var result = await _userManager.CreateAsync(user, registerDTO.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => Error.Validation(e.Code, e.Description, e.Description))
                    .ToList();

                return Result<bool>.Failure(
                    errors,
                    "فشل إنشاء الحساب",
                    "Registration failed"
                );
            }
            if (registerDTO.ProfileImage != null)
            {
                var uploadResult = await _fileStorageService
                    .UploadImageAsync(registerDTO.ProfileImage, "users/profiles");

                if (uploadResult.IsSuccess)
                {
                    user.ImageUrl = uploadResult.Data!.Url;
                    user.ImagePublicId = uploadResult.Data.PublicId;

                    await _userManager.UpdateAsync(user);
                }
            }

            // generate token
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token)
            );
            var verificationLink = $"{_configuration["Urls:BaseUrl"]}/api/Authentication/verify-email?email={user.Email}&token={encodedToken}";

            await _emailService.SendVerificationEmailAsync(user.Email, verificationLink);

            return Result<bool>.Success(
                true,
                "تم إنشاء الحساب بنجاح. يرجى التحقق من بريدك الإلكتروني لتفعيل الحساب.",
                "Registration successful. Please check your email to verify your account."
            );
        }

        public async Task<Result<bool>> VerifyEmailAsync(string email, string token)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result<bool>.Failure(
                    new List<Error> { Error.NotFound("Email", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found");

            var decodedTokenBytes = WebEncoders.Base64UrlDecode(token);
            var decodedToken = Encoding.UTF8.GetString(decodedTokenBytes);

            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => Error.Validation(e.Code, e.Description, e.Description))
                    .ToList();
                return Result<bool>.Failure(errors, "فشل تفعيل الحساب", "Email verification failed");
            }
            user.IsEmailConfirmed = true;
            await _userManager.UpdateAsync(user);
            return Result<bool>.Success(true, "تم تفعيل الحساب بنجاح", "Email verified successfully");
        }

        public async Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequestDTO request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return Result<bool>.Failure(
                    new List<Error> { Error.NotFound("Email", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found");

            // Invalidate previous OTPs
            await _otpRepository.InvalidateAllForEmailAsync(request.Email);
            await _otpRepository.SaveChangesAsync();

            // Generate 4-digit OTP
            var otpCode = GenerateOtp();

            var otp = new OtpCode
            {
                Email = request.Email,
                Code = otpCode,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _otpRepository.AddAsync(otp);
            await _otpRepository.SaveChangesAsync();

            // Send OTP email
            await _emailService.SendOtpEmailAsync(request.Email, otpCode);

            return Result<bool>.Success(true, "تم إرسال رمز التحقق إلى بريدك الإلكتروني", "OTP sent to email");
        }

        public async Task<Result<bool>> VerifyOtpAsync(VerifyOtpRequestDTO request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return Result<bool>.Failure(
                    null,
                    "المستخدم غير موجود", "User not found");

            var otp = await _otpRepository.GetLatestByEmailAsync(request.Email);

            if (otp is null)
                return Result<bool>.Failure(null, "رمز التحقق غير موجود. يرجى طلب رمز جديد.", "OTP not found. Please request a new one.");    
            if (otp.IsUsed)
                return Result<bool>.Failure(null, "رمز التحقق تم استخدامه بالفعل. يرجى طلب رمز جديد.", "OTP has already been used. Please request a new one.");

            if (otp.ExpiresAt < DateTime.UtcNow)
                return Result<bool>.Failure(null, "رمز التحقق انتهت صلاحيته. يرجى طلب رمز جديد.", "OTP has expired. Please request a new one.");

            if (otp.Code != request.Otp)
                return Result<bool>.Failure(null, "رمز التحقق غير صحيح. يرجى المحاولة مرة أخرى.", "Invalid OTP. Please try again.");

            return Result<bool>.Success(true, "تم التحقق من رمز التحقق بنجاح", "OTP verified successfully");
        }

        public async Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequestDTO request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return Result<bool>.Failure(null, "المستخدم غير موجود", "User not found");

            var otp = await _otpRepository.GetLatestByEmailAsync(request.Email);
            if (otp is null || otp.IsUsed || otp.ExpiresAt < DateTime.UtcNow)
                return Result<bool>.Failure(null, "رمز التحقق غير صالح. يرجى طلب رمز جديد.", "Invalid OTP. Please request a new one.");

            // Mark OTP as used
            otp.IsUsed = true;
            await _otpRepository.SaveChangesAsync();

            // Remove old password and set new one
            var reset = await _userManager.ResetPasswordAsync(user, await _userManager.GeneratePasswordResetTokenAsync(user), request.NewPassword);
            if (!reset.Succeeded)
            {
                var errors = reset.Errors
                    .Select(e => Error.Validation(e.Code, e.Description, e.Description))
                    .ToList();
                return Result<bool>.Failure(errors, "فشل إعادة تعيين كلمة المرور", "Password reset failed");
            }
            return Result<bool>.Success(true, "تم إعادة تعيين كلمة المرور بنجاح", "Password reset successful");
        }
        public async Task<Result<bool>> ResendVerificationEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.NotFound("Email", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found");
            }   
            if(user.Email is null)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.Failure("Email", "المستخدم لا يملك بريد إلكتروني", "User does not have an email") },
                    "المستخدم لا يملك بريد إلكتروني", "User does not have an email");
            }
            if (user.EmailConfirmed)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.Failure("Email", "الحساب مفعل بالفعل", "Account already verified") },
                    "الحساب مفعل بالفعل", "Account already verified");
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var verificationLink = $"{_configuration["Urls:BaseUrl"]}/api/Authentication/verify-email?email={user.Email}&token={encodedToken}";
            await _emailService.SendVerificationEmailAsync(user.Email, verificationLink);

                var cacheKey = $"resend_verification_{email}";
                if (_cache.TryGetValue(cacheKey, out _))
                {
                    return Result<bool>.Failure(
                        new List<Error> { Error.Failure("TooManyRequests", "يرجى الانتظار قبل طلب رابط تفعيل جديد", "Please wait before requesting a new verification link") },
                        "يرجى الانتظار قبل طلب رابط تفعيل جديد", "Please wait before requesting a new verification link",
                        429);
            }

            _cache.Set(cacheKey, true, TimeSpan.FromMinutes(2));

            return Result<bool>.Success(true, "تم إرسال رابط التفعيل", "Verification email resent successfully");
        }

        #region UserService
        public async Task<Result<AddressAndPhoneNumberDTO>> UpdateAddressAsync(string userId, AddressAndPhoneNumberDTO dto)
        {
            var user = await _userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(u => u.Id == userId);
            if (user is null)
                return Result<AddressAndPhoneNumberDTO>.Failure(
                    new List<Error> { Error.NotFound("UserId", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found");

            //if (dto.Governorate != null)
            //{
            //    var mappedGovernorate = ArabicMapper.MapEgyptianGovernorate(dto.Governorate);

            //    if (!Enum.TryParse<EgyptianGovernorate>(mappedGovernorate,ignoreCase: true, out var governorate))
            //    {
            //        return Result<AddressAndPhoneNumberDTO>.Failure(
            //        new List<Error> { Error.Validation("Governorate", "المحافظة غير صالحة", "Invalid governorate") },
            //       "المحافظة غير صالحة", "Invalid governorate");             
            //    }
            //    if (mappedGovernorate is null)
            //    {   return Result<AddressAndPhoneNumberDTO>.Failure(
            //            new List<Error> { Error.Validation("Governorate", "المحافظة غير صحيحة", "Invalid governorate") },
            //            "المحافظة غير صحيحة", "Invalid governorate");
            //    }
            //}
            if (user.Address is null)
            {
                user.Address = new Address
                {
                    City = dto.City,
                    Street = dto.Street,
                    Governorate = dto.Governorate
                };
            }
            user.Address.City = dto.City;
            user.Address.Street = dto.Street;
            user.Address.Governorate = dto.Governorate;
            user.PhoneNumber = dto.PhoneNumber;
            await _userManager.UpdateAsync(user);
            var responseDto = new AddressAndPhoneNumberDTO
            {
                City = user.Address.City,
                Street = user.Address.Street,
                Governorate = user.Address.Governorate,
                PhoneNumber = user.PhoneNumber
            };
            return Result<AddressAndPhoneNumberDTO>.Success(responseDto, "تم تحديث العنوان ورقم الهاتف بنجاح", "Address and phone number updated successfully");
        }

        public async Task<Result<AddressAndPhoneNumberDTO>> GetAddressAysnc(string userId)
        {
            var user = await _userManager.Users.Include(x => x.Address).FirstOrDefaultAsync(u => u.Id == userId);
            if (user is null)
                return Result<AddressAndPhoneNumberDTO>.Failure(
                    new List<Error> { Error.NotFound("UserId", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found");
            if (user.Address is null)
                return Result<AddressAndPhoneNumberDTO>.Failure(
                    new List<Error> { Error.NotFound("Address", "العنوان غير موجود", "Address not found") },
                    "العنوان غير موجود", "Address not found");
            var responseDto = new AddressAndPhoneNumberDTO
            {
                City = user.Address.City,
                Street = user.Address.Street,
                Governorate = user.Address.Governorate,
                PhoneNumber = user.PhoneNumber
            };
            return Result<AddressAndPhoneNumberDTO>.Success(responseDto, "تم جلب العنوان ورقم الهاتف بنجاح", "Address and phone number retrieved successfully");
        }

        public async Task<Result<AuthResponseDTO>> UpdateUserAysnc(string userId, UpdateUserDTO updateUserDTO)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result<AuthResponseDTO>.Failure(
                    new List<Error> { Error.NotFound("UserId", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found");
            user.FirstName = updateUserDTO.FirstName ?? user.FirstName;
            user.LastName = updateUserDTO.LastName ?? user.LastName;
            user.PhoneNumber = updateUserDTO.PhoneNumber ?? user.PhoneNumber;
            if (updateUserDTO.Email is not null)
            {
                var emailExists = await _userManager.FindByEmailAsync(updateUserDTO.Email);
                if (emailExists != null && emailExists.Id != userId)
                {
                    return Result<AuthResponseDTO>.Failure(
                        new List<Error> { Error.Failure("Email", "الإيميل مستخدم بالفعل", "Email already exists") },
                        "الإيميل مستخدم بالفعل",
                        "Email already exists"
                    );
                }
            }
            user.Email = updateUserDTO.Email ?? user.Email;
            if (!string.IsNullOrEmpty(updateUserDTO.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetPassResult = await _userManager.ResetPasswordAsync(user, token, updateUserDTO.Password);
                if (!resetPassResult.Succeeded)
                {
                    var errors = resetPassResult.Errors
                        .Select(e => Error.Validation(e.Code, e.Description, e.Description))
                        .ToList();
                    return Result<AuthResponseDTO>.Failure(errors, "فشل تحديث كلمة المرور", "Password update failed");
                }
            }
            if (updateUserDTO.ProfileImage != null)
            {
                // لو عنده صورة قديمة احذفها الأول
                if (!string.IsNullOrEmpty(user.ImagePublicId))
                    await _fileStorageService.DeleteImageAsync(user.ImagePublicId);
                // ارفع الجديدة
                var uploadResult = await _fileStorageService.UploadImageAsync(updateUserDTO.ProfileImage, "users/profiles");
                if (uploadResult.IsSuccess)
                {
                    user.ImageUrl = uploadResult.Data!.Url;
                    user.ImagePublicId = uploadResult.Data.PublicId;
                }
            }
            await _userManager.UpdateAsync(user);
            var userAddress = await _userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(id => id.Id == user.Id);
            var response = new AuthResponseDTO
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                City = userAddress?.Address?.City,
                street = userAddress?.Address?.Street,
                Governorate = userAddress?.Address?.Governorate,
                ImagePublicId = user.ImagePublicId,
                ImageUrl = user.ImageUrl,
                AverageRate = user.AverageRate
            };
            return Result<AuthResponseDTO>.Success(response, "تم تحديث بيانات المستخدم بنجاح", "User updated successfully");
        }

        public async Task<Result<FileUploadResultDTO>> UpdateProfileImageAysnc(string userId, IFormFile newImage)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result<FileUploadResultDTO>.Failure(
                    new List<Error> { Error.NotFound("UserId", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found");

            // لو عنده صورة قديمة احذفها الأول
            if (!string.IsNullOrEmpty(user.ImagePublicId))
                await _fileStorageService.DeleteImageAsync(user.ImagePublicId);

            // ارفع الجديدة
            var uploadResult = await _fileStorageService.UploadImageAsync(newImage, "users/profiles");
            if (!uploadResult.IsSuccess)
                return Result<FileUploadResultDTO>.Failure(null, uploadResult.MessageAr, uploadResult.MessageEn);

            // احفظ الـ URL في الـ Database
            user.ImageUrl = uploadResult.Data!.Url;
            user.ImagePublicId = uploadResult.Data.PublicId;
            var data = new FileUploadResultDTO
            {
                Url = user.ImageUrl,
                PublicId = user.ImagePublicId
            };
            await _userManager.UpdateAsync(user);

            return Result<FileUploadResultDTO>.Success(data, "تم تحديث الصورة بنجاح", "Profile image updated");
        }

        public async Task<Result<List<AuthResponseDTO>>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.Include(u => u.Address).ToListAsync();
            var response = users.Select(user => new AuthResponseDTO
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                City = user.Address?.City,
                street = user.Address?.Street,
                Governorate = user.Address?.Governorate,
                ImagePublicId = user.ImagePublicId,
                ImageUrl = user.ImageUrl ?? null,
                AverageRate = user.AverageRate
            }).ToList();
            return Result<List<AuthResponseDTO>>.Success(response, "تم جلب المستخدمين بنجاح", "Users retrieved successfully");
        }
        public async Task<Result<AuthResponseDTO>> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Id == userId);
            if (user is null)
                return Result<AuthResponseDTO>.Failure(
                    new List<Error> { Error.NotFound("UserId", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found");
            var response = new AuthResponseDTO
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                City = user.Address?.City,
                street = user.Address?.Street,
                Governorate = user.Address?.Governorate,
                ImagePublicId = user.ImagePublicId,
                ImageUrl = user.ImageUrl ?? null,
                AverageRate = user.AverageRate
            };
            return Result<AuthResponseDTO>.Success(response, "تم جلب بيانات المستخدم بنجاح", "User retrieved successfully");
        }

        public async Task UpdateUserAverageRateAsync(string userId)
        {
            var reviewRepo = _unitOfWork.GetRepository<Review, int>();

            // جلب كل reviews اللي اتكتبت عن الـ user ده
            var spec = new ReviewUserRatesSpecification(userId);
            var reviews = await reviewRepo.GetAllAsync(spec);

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return;

            user.AverageRate =  reviews.Any()
                ? reviews.Average(r => r.Rate)
                : 0;

            await _userManager.UpdateAsync(user);

        }
        public async Task<Result<bool>> DeleteProfileImageAsync(string userId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user is null)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.NotFound("UserId", "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found");
            }

            if (user.ImagePublicId is null)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.NotFound("ProfileImage", "صورة الملف الشخصي غير موجودة", "Profile image not found") },
                    "صورة الملف الشخصي غير موجودة", "Profile image not found");
            }

            var deleteResult = await _fileStorageService.DeleteImageAsync(user.ImagePublicId);

            if (!deleteResult.IsSuccess)
            {
                return Result<bool>.Failure(
                    null,
                    deleteResult.MessageAr ?? "فشل حذف الصورة",
                    deleteResult.MessageEn ?? "Failed to delete profile image"
                );
            }
               
            user.ImageUrl = null;
            user.ImagePublicId = null;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return Result<bool>.Failure(
                    updateResult.Errors.Select(e => Error.Failure(e.Code, e.Description, e.Description)).ToList(),
                    "فشل تحديث بيانات المستخدم", "Failed to update user data");

            return Result<bool>.Success(true, "تم حذف الصورة بنجاح", "Profile image deleted successfully");
        }

        #endregion

        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var Claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.UserName!)
            };
            var Roles = await _userManager.GetRolesAsync(user);
            foreach (var role in Roles)
            {
                Claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var secretKey = _configuration["JwtOptions:SecretKey"];
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var credentials = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtOptions:Issuer"],
                audience: _configuration["JwtOptions:Audience"],
                claims: Claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        private DateTime GetTokenExpiry()
        {
            var day = int.Parse(_configuration["JwtSettings:ExpiryInDays"] ?? "2");
            return DateTime.UtcNow.AddDays(day);
        }
        private static string GenerateOtp()
        {
            var random = new Random();
            return random.Next(1000, 9999).ToString();
        }

       
    }
}
