namespace ADHD_PRO.Api.DTOs
{
    public record CreateInteractionDto(
         int ChildId,
         int? TaskId = null,
         int? StepId = null,
         string InteractionType = "voice", // voice, motion, game, other
         decimal? EngagementLevel = null,
         int DurationSeconds = 0,
         string Outcome = "partial", // success, partial, failure
         string? Notes = null);
}
