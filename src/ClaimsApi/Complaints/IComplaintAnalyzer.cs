namespace ClaimsApi.Complaints;

public interface IComplaintAnalyzer
{
    Task<AnalyzeComplaintResponseDto> AnalyzeAsync(string description);
}