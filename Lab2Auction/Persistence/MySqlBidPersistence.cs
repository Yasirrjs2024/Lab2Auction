// MySqlBidPersistence.cs
using Lab2Auction.Data;
using Lab2Auction.Models;
using Microsoft.EntityFrameworkCore;
namespace Lab2Auction.Persistence;
public class MySqlBidPersistence : IBidPersistence
{
    private readonly AuctionDbContext _dbContext;
    public MySqlBidPersistence(AuctionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<BidDb>> GetAllBidsAsync()
    {
        return await _dbContext.Bid.Include(b => b.Auction).ToListAsync();
    }

    public async Task<List<BidDb>> GetBidsByUserAsync(string userId)
    {
        return await _dbContext.Bid
            .Include(b => b.Auction)
            .Where(b => b.UserId == userId && b.Auction.EndDate > DateTime.Now)
            .OrderByDescending(b => b.BidDate)
            .ToListAsync();
    }

    public async Task<List<BidDb>> GetBidsForAuctionAsync(int auctionId)
    {
        return await _dbContext.Bid
            .Where(b => b.AuctionId == auctionId)
            .OrderByDescending(b => b.Amount)
            .ToListAsync();
    }

    public async Task<BidDb> GetBidDetailsAsync(int bidId)
    {
        return await _dbContext.Bid
            .Include(b => b.Auction)
            .FirstOrDefaultAsync(b => b.Id == bidId);
    }

    public async Task<BidDb> PlaceBidAsync(BidDb bid)
    {
        _dbContext.Add(bid);
        await _dbContext.SaveChangesAsync();
        return bid;
    }

    public async Task<bool> DeleteBidAsync(int bidId, string userId)
    {
        var bid = await _dbContext.Bid
            .Where(b => b.Id == bidId && b.UserId == userId)
            .SingleOrDefaultAsync();
        if (bid == null)
            return false;
        _dbContext.Bid.Remove(bid);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CanUserPlaceBidAsync(int auctionId, string userId)
    {
        var auction = await _dbContext.Auction.FindAsync(auctionId);
        if (auction == null || auction.UserId == userId || auction.EndDate <= DateTime.Now)
            return false;
        return true;
    }
}