// MySqlAuctionPersistence.cs
using Lab2Auction.Data;
using Lab2Auction.Models;
using Microsoft.EntityFrameworkCore;
namespace Lab2Auction.Persistence;
public class MySqlAuctionPersistence : IAuctionPersistence
    {
        private readonly AuctionDbContext _dbContext;
        public MySqlAuctionPersistence(AuctionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<AuctionDb>> GetOngoingAuctionsAsync()
        {
            return await _dbContext.Auction
                .Where(a => a.EndDate > DateTime.Now)
                .OrderBy(a => a.EndDate)
                .ToListAsync();
        }

        public async Task<AuctionDb> GetAuctionDetailsAsync(int auctionId)
        {
            return await _dbContext.Auction
                .Include(a => a.Bids.OrderByDescending(b => b.Amount))
                .FirstOrDefaultAsync(a => a.Id == auctionId && a.EndDate > DateTime.Now);
        }

        public async Task<AuctionDb> CreateAuctionAsync(AuctionDb auction)
        {
            _dbContext.Add(auction);
            await _dbContext.SaveChangesAsync();
            return auction;
        }

        public async Task<List<AuctionDb>> GetAuctionsByUserIdAsync(string userId)
        {
            return await _dbContext.Auction
                .Where(a => a.UserId == userId && a.EndDate > DateTime.Now)
                .OrderByDescending(a => a.EndDate)
                .ToListAsync();
        }

        public async Task<bool> UpdateAuctionAsync(AuctionDb auction)
        {
            var existingAuction = await _dbContext.Auction
                .FirstOrDefaultAsync(a => a.Id == auction.Id && a.UserId == auction.UserId);

            if (existingAuction == null || existingAuction.EndDate <= DateTime.Now)
                return false;

            _dbContext.Entry(existingAuction).CurrentValues.SetValues(auction);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAuctionAsync(int auctionId, string userId)
        {
            var auction = await _dbContext.Auction
                .FirstOrDefaultAsync(a => a.Id == auctionId && a.UserId == userId);

            if (auction == null)
                return false;

            _dbContext.Auction.Remove(auction);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<AuctionDb>> GetWonAuctionsByUserIdAsync(string userId)
        {
            return await _dbContext.Auction
                .Include(a => a.Bids)
                .Where(a => a.EndDate <= DateTime.Now && 
                            a.Bids.OrderByDescending(b => b.Amount).FirstOrDefault().UserId == userId)
                .OrderByDescending(a => a.EndDate)
                .ToListAsync();
        }
    }