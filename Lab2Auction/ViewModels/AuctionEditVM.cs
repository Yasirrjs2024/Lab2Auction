// AuctionEditVM.cs
using System.ComponentModel.DataAnnotations;
namespace Lab2Auction.ViewModels
{
	// Model used for editing auction details.
    public class AuctionEditVM
    {
        public int Id { get; set; }
        [Required]
        public string? Description { get; set; }
    }
}
