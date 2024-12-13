// IAuctionPersistence.cs
using Lab2Auction.Models;
namespace Lab2Auction.Persistence;
public interface IAuctionPersistence
{
    Task<List<AuctionDb>> GetOngoingAuctionsAsync();
    Task<AuctionDb> GetAuctionDetailsAsync(int auctionId);
    Task<AuctionDb> CreateAuctionAsync(AuctionDb auction);
    Task<List<AuctionDb>> GetAuctionsByUserIdAsync(string userId);
    Task<bool> UpdateAuctionAsync(AuctionDb auction);
    Task<bool> DeleteAuctionAsync(int auctionId, string userId);
    Task<List<AuctionDb>> GetWonAuctionsByUserIdAsync(string userId);
}