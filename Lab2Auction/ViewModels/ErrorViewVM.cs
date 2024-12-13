namespace Lab2Auction.ViewModels;
public class ErrorViewVM
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}