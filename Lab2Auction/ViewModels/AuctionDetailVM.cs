// AuctionDetailVM.cs
namespace Lab2Auction.ViewModels
{
    public class AuctionDetailVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal StartingPrice { get; set; }
        public DateTime EndDate { get; set; }
        public string? UserEmail { get; set; }
        public List<BidDetailVM> Bids { get; set; } = new List<BidDetailVM>();
    }
}