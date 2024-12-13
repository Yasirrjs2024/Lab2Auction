// BidDb.cs
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace Lab2Auction.Models
{
	// Represents a bid placed in an auction
    public class BidDb
    {
        public int Id { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        [Required]
        public DateTime BidDate { get; set; }
        [Required]
        public int AuctionId { get; set; } // FK to AuctionDb        
        public string? UserId { get; set; } // string reference to User ID
        public string? UserEmail { get; set; }
		// The auction that the bid is associated with.
        public virtual AuctionDb? Auction { get; set; }
    }
}
