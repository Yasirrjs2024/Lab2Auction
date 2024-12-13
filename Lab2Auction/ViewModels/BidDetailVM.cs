// BidDetailVM.cs
namespace Lab2Auction.ViewModels;
public class BidDetailVM
{
        public decimal Amount { get; set; }
        public DateTime BidDate { get; set; }
        public string? AuctionName { get; set; } 
        public string? BidderEmail { get; set; }   
        public string? AuctionOwnerEmail { get; set; }
}