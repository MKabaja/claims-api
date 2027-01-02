using System.ComponentModel.DataAnnotations;
namespace ClaimsApi.Complaints;


public record AnalyzeComplaintRequestDto
(
    [Required]
    string OrderNumber,

    [Required]
    [StringLength(2000, MinimumLength = 10)]
    string Description
);

public record AnalyzeComplaintResponseDto
(
    ComplaintCategory Category,
    ComplaintPriority Priority,
    string Summary,
    string ReplyDraft,
    bool NeedsManualReview,
    string Source
);