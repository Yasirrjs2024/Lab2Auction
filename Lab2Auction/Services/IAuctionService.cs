// IAuctionService.cs
using Lab2Auction.Models;
using Lab2Auction.ViewModels;
namespace Lab2Auction.Services
{
    // Service interface for managing auctions.
    public interface IAuctionService
    {
        Task<List<AuctionDb>> GetOngoingAuctionsAsync();
        Task<AuctionDb> GetAuctionDetailsAsync(int auctionId);
        Task<AuctionDb> CreateAuctionAsync(AuctionCreateVM auctionVm, string userId, string userEmail);
        Task<List<AuctionDb>> GetAuctionsByUserIdAsync(string userId);
        Task<bool> UpdateAuctionAsync(AuctionEditVM updatedAuction, string userId);
        Task<bool> DeleteAuctionAsync(int auctionId, string userId);
        Task<List<AuctionDb>> GetWonAuctionsByUserIdAsync(string userId);
    }
}
