// AuctionDb.cs
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace Lab2Auction.Models
{
	// Represents an auction with details such as name, description, 
    // starting price, end date, and associated bids.
    public class AuctionDb
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Description { get; set; }
        // The starting price for the auction, stored as a decimal with 
        // precision of 18 and scale of 2 in the database.
		[Required]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal StartingPrice { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        public string? UserId { get; set; } // string reference to User ID
        public string? UserEmail { get; set; }
		// The collection of bids associated with the auction.
        public virtual ICollection<BidDb> Bids { get; set; } = new List<BidDb>();
    }
}
