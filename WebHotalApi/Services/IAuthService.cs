using WebHotalApi.DTOs;

namespace WebHotalApi.Services
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);
        Task<string> LoginAsync(LoginDto dto);

        // ✅ دالة تسجيل الدخول بجوجل
        Task<string> ExternalLoginAsync(GoogleLoginDto dto);
    }
}
