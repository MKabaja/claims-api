namespace ClaimsApi.Complaints;

public record AnalyzeComplaintRequestDto
(
    string OrderNumber,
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