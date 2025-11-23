// DTOs/TaskDto.cs
using System.Text.Json.Serialization;

namespace ADHD_PRO.Api.DTOs
{
    public record TaskDto(
        int Id,
        [property: JsonPropertyName("child_id")] int ChildId,
        string Title,
        string? Description,
        [property: JsonPropertyName("due_date")] DateTime DueDate,
        string Priority,
        string Status,
        string Type,
        [property: JsonPropertyName("proof_image_url")] string? ProofImageUrl,
        [property: JsonPropertyName("ai_response")] string? AiResponse,
        [property: JsonPropertyName("robot_action")] string? RobotAction,
        [property: JsonPropertyName("created_at")] DateTime CreatedAt,
        [property: JsonPropertyName("completed_at")] DateTime? CompletedAt,
        List<TaskStepDto> Steps);

    public record CreateTaskDto(
        [property: JsonPropertyName("child_id")] int ChildId,
        string Title,
        string? Description,
        [property: JsonPropertyName("due_date")] DateTime DueDate,
        string Priority = "medium",
        string Type = "image",
        [property: JsonPropertyName("robot_action")] string? RobotAction = null,
        List<CreateTaskStepDto>? Steps = null);

    public record UpdateTaskDto(
        string? Title = null,
        string? Description = null,
        [property: JsonPropertyName("due_date")] DateTime? DueDate = null,
        string? Priority = null,
        string? Status = null,
        string? Type = null,
        [property: JsonPropertyName("robot_action")] string? RobotAction = null);

    public record TaskStepDto(
        int Id, 
        [property: JsonPropertyName("step_number")] int StepNumber, 
        string Description, 
        string Status, 
        [property: JsonPropertyName("duration_seconds")] int DurationSeconds);

    public record CreateTaskStepDto(
        [property: JsonPropertyName("step_number")] int StepNumber,
        string Description,
        [property: JsonPropertyName("duration_seconds")] int DurationSeconds = 30);
}