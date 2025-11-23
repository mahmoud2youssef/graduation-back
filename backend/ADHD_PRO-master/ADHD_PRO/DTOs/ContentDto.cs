// DTOs/ContentDto.cs
namespace ADHD_PRO.Api.DTOs
{
    public record EducationalContentDto(
        int Id,
        string Title,
        string Description,
        string Category,
        string? Source,
        string? MediaUrl);

    public record CreateContentDto(
        string Title,
        string Description,
        string Category = "tips",
        string? Source = null,
        IFormFile? MediaFile = null);
}