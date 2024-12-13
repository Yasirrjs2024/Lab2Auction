// AuctionCreateVM.cs
using System.ComponentModel.DataAnnotations;
namespace Lab2Auction.ViewModels
{
    public class AuctionCreateVM
    {
        [Required]
        public string? Name { get; set; }
        
        [Required]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "The starting price must be greater than zero.")]
        public decimal StartingPrice { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
    }
}
