// IBidPersistence.cs
using Lab2Auction.Models;
namespace Lab2Auction.Persistence;
public interface IBidPersistence
{
    Task<List<BidDb>> GetAllBidsAsync();
    Task<List<BidDb>> GetBidsByUserAsync(string userId);
    Task<List<BidDb>> GetBidsForAuctionAsync(int auctionId);
    Task<BidDb> GetBidDetailsAsync(int bidId);
    Task<BidDb> PlaceBidAsync(BidDb bid);
    Task<bool> DeleteBidAsync(int bidId, string userId);
    Task<bool> CanUserPlaceBidAsync(int auctionId, string userId);
}