namespace ClaimsApi.Complaints;

public class ManualReviewAnalyzer : IComplaintAnalyzer
{
    public Task<AnalyzeComplaintResponseDto> AnalyzeAsync(string description)
    {
        var response = new AnalyzeComplaintResponseDto(
            Category: ComplaintCategory.Other,
            Priority: ComplaintPriority.Normal,
            Summary: "",
            ReplyDraft: "",
            NeedsManualReview: true,
            Source: "manual"
        );

        return Task.FromResult(response);
    }
}