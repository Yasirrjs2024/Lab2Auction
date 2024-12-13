// AuctionService.cs
using AutoMapper;
using Lab2Auction.Models;
using Lab2Auction.Persistence;
using Lab2Auction.ViewModels;

namespace Lab2Auction.Services
{
    // Service for managing auction-related operations.
    public class AuctionService : IAuctionService
    {
        private readonly IAuctionPersistence _auctionPersistence;
        private readonly IMapper _mapper;

        public AuctionService(IAuctionPersistence auctionPersistence, IMapper mapper)
        {
            _auctionPersistence = auctionPersistence;
            _mapper = mapper;
        }

        public async Task<List<AuctionDb>> GetOngoingAuctionsAsync()
        {
            return await _auctionPersistence.GetOngoingAuctionsAsync();
        }

        public async Task<AuctionDb> GetAuctionDetailsAsync(int auctionId)
        {
            return await _auctionPersistence.GetAuctionDetailsAsync(auctionId);
        }

        public async Task<AuctionDb> CreateAuctionAsync(AuctionCreateVM auctionVm, string userId, string userEmail)
        {
            var auction = _mapper.Map<AuctionDb>(auctionVm);
            auction.UserId = userId;
            auction.UserEmail = userEmail;
            return await _auctionPersistence.CreateAuctionAsync(auction);
        }

        public async Task<List<AuctionDb>> GetAuctionsByUserIdAsync(string userId)
        {
            return await _auctionPersistence.GetAuctionsByUserIdAsync(userId);
        }

        public async Task<bool> UpdateAuctionAsync(AuctionEditVM updatedAuction, string userId)
        {
            var auction = await _auctionPersistence.GetAuctionDetailsAsync(updatedAuction.Id);
            if (auction == null || auction.UserId != userId || auction.EndDate <= DateTime.Now)
                return false;

            auction.Description = updatedAuction.Description;
            return await _auctionPersistence.UpdateAuctionAsync(auction);
        }

        public async Task<bool> DeleteAuctionAsync(int auctionId, string userId)
        {
            return await _auctionPersistence.DeleteAuctionAsync(auctionId, userId);
        }

        public async Task<List<AuctionDb>> GetWonAuctionsByUserIdAsync(string userId)
        {
            return await _auctionPersistence.GetWonAuctionsByUserIdAsync(userId);
        }
    }
}

