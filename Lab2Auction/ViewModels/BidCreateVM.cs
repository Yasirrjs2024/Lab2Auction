// BidCreateVM.cs
using System.ComponentModel.DataAnnotations;
namespace Lab2Auction.ViewModels;
public class BidCreateVM
{
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "The bid amount must be greater than zero.")]
    public decimal Amount { get; set; }
    [Required]
    public int AuctionId { get; set; }  
}