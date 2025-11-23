// DTOs/ChildDto.cs
using System.Text.Json.Serialization;

namespace ADHD_PRO.Api.DTOs
{
    public record ChildDto(
        int Id,
        string Name,
        int Age,
        string Gender,
        [property: JsonPropertyName("adhd_severity")] string AdhdSeverity,
        [property: JsonPropertyName("profile_picture")] string? ProfilePicture);

    public record AddChildDto(
        string Name,
        int Age,
        string Gender = "other",
        [property: JsonPropertyName("adhd_severity")] string AdhdSeverity = "moderate",
        IFormFile? ProfilePicture = null);

    public record UpdateChildDto(
        string? Name = null,
        int? Age = null,
        string? Gender = null,
        [property: JsonPropertyName("adhd_severity")] string? AdhdSeverity = null,
        IFormFile? ProfilePicture = null);
}