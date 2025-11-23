// DTOs/VerificationResultDto.cs
using System.Text.Json.Serialization;

namespace ADHD_PRO.Api.DTOs
{
    public record VerificationResultDto(
        [property: JsonPropertyName("task_id")] int TaskId,
        [property: JsonPropertyName("is_verified")] bool IsVerified,
        [property: JsonPropertyName("ai_response")] string? AiResponse,
        [property: JsonPropertyName("confidence")] double? Confidence,
        [property: JsonPropertyName("message")] string? Message,
        [property: JsonPropertyName("verified_at")] DateTime VerifiedAt);

    public record SubmitTaskDto(
        [property: JsonPropertyName("is_completed")] bool? IsCompleted = null,
        string? Notes = null);
}
