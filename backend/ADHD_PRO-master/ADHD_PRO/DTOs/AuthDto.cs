// DTOs/AuthDto.cs
using System.Text.Json.Serialization;

namespace ADHD_PRO.Api.DTOs
{
    public record RegisterDto(
        string Username, 
        string Email, 
        string Password, 
        [property: JsonPropertyName("full_name")] string? FullName, 
        [property: JsonPropertyName("phone_number")] string? PhoneNumber);
    
    public record LoginDto(
        [property: JsonPropertyName("username_or_email")] string UsernameOrEmail,
        string Password);
    
    public record AuthResponseDto(
        string Token, 
        UserDto User);
    
    public record UserDto(
        int Id, 
        string Name,
        [property: JsonPropertyName("full_name")] string? FullName,
        string Email,
        [property: JsonPropertyName("has_child_profile")] bool HasChildProfile,
        [property: JsonPropertyName("child_id")] int? ChildId = null,
        [property: JsonPropertyName("child_name")] string? ChildName = null);
}