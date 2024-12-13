// BidDeleteVM.cs
namespace Lab2Auction.ViewModels;
public class BidDeleteVM
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime BidDate { get; set; }
    public string? UserEmail { get; set; }  
    public string? AuctionName { get; set; }
}