using ADHD_PRO.Api.DTOs;
using ADHD_PRO.Api.Models;
using AutoMapper;

namespace ADHD_PRO.Api.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }

    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        public AuthService(AppDbContext context, ITokenService tokenService, IMapper mapper)
        {
            _context = context;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username || u.Email == dto.Email))
                throw new Exception("المستخدم موجود بالفعل");

            var user = _mapper.Map<User>(dto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // No child profile on registration
            var userDto = new UserDto(
                user.Id,
                user.Username,
                user.FullName,
                user.Email,
                HasChildProfile: false,
                ChildId: null,
                ChildName: null
            );

            return new AuthResponseDto(_tokenService.GenerateToken(user), userDto);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Children)
                .FirstOrDefaultAsync(u => u.Username == dto.UsernameOrEmail || u.Email == dto.UsernameOrEmail);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("بيانات الدخول غير صحيحة");

            // Get first child if exists
            var firstChild = user.Children.FirstOrDefault();
            var userDto = new UserDto(
                user.Id,
                user.Username,
                user.FullName,
                user.Email,
                HasChildProfile: firstChild != null,
                ChildId: firstChild?.Id,
                ChildName: firstChild?.Name
            );

            return new AuthResponseDto(_tokenService.GenerateToken(user), userDto);
        }
    }
}
