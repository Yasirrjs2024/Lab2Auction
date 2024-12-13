// IBidService.cs
using Lab2Auction.Models;
using System.Security.Claims;
using Lab2Auction.ViewModels;
namespace Lab2Auction.Services
{
    // Service interface for managing bids in auctions.
    public interface IBidService
    {
        Task<List<BidDb>> GetAllBidsAsync();
        Task<List<BidDb>> GetBidsByUserAsync(ClaimsPrincipal user);
        Task<List<BidDb>> GetBidsForAuctionAsync(int auctionId);
        Task<BidDb> GetBidDetailsAsync(int bidId);
        Task<bool> DeleteBidAsync(int bidId, ClaimsPrincipal user);
        Task<bool> CanUserPlaceBidAsync(int auctionId, ClaimsPrincipal user);
        Task<BidDb?> PlaceBidAsync(BidCreateVM bidVm, ClaimsPrincipal user);
    }
}
