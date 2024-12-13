// BidService.cs
using Lab2Auction.Models;
using System.Security.Claims;
using AutoMapper;
using Lab2Auction.Areas.Identity.Data;
using Lab2Auction.Persistence;
using Lab2Auction.ViewModels;
using Microsoft.AspNetCore.Identity;
namespace Lab2Auction.Services
{
    // Service for managing bid-related operations.
    public class BidService : IBidService
    {
        private readonly IBidPersistence _bidPersistence;
        private readonly IAuctionPersistence _auctionPersistence;
        private readonly IMapper _mapper;
        private readonly UserManager<AccountUser> _userManager;

        public BidService(IBidPersistence bidPersistence, IAuctionPersistence auctionPersistence, IMapper mapper, UserManager<AccountUser> userManager)
        {
            _bidPersistence = bidPersistence;
            _auctionPersistence = auctionPersistence;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<List<BidDb>> GetAllBidsAsync()
        {
            return await _bidPersistence.GetAllBidsAsync();
        }

        public async Task<List<BidDb>> GetBidsByUserAsync(ClaimsPrincipal user)
        {
            var userId = _userManager.GetUserId(user);
            return await _bidPersistence.GetBidsByUserAsync(userId);
        }

        public async Task<List<BidDb>> GetBidsForAuctionAsync(int auctionId)
        {
            return await _bidPersistence.GetBidsForAuctionAsync(auctionId);
        }

        public async Task<BidDb> GetBidDetailsAsync(int bidId)
        {
            return await _bidPersistence.GetBidDetailsAsync(bidId);
        }

        public async Task<bool> DeleteBidAsync(int bidId, ClaimsPrincipal user)
        {
            var userId = _userManager.GetUserId(user);
            return await _bidPersistence.DeleteBidAsync(bidId, userId);
        }

        public async Task<bool> CanUserPlaceBidAsync(int auctionId, ClaimsPrincipal user)
        {
            var userId = _userManager.GetUserId(user);
            var auction = await _auctionPersistence.GetAuctionDetailsAsync(auctionId);
            if (auction == null || auction.UserId == userId || auction.EndDate <= DateTime.Now)
            {
                return false;
            }
            var bids = await _bidPersistence.GetBidsForAuctionAsync(auctionId);
            var currentHighestBidAmount = bids.Any() ? bids.Max(b => b.Amount) : 0;
            return currentHighestBidAmount == 0 || currentHighestBidAmount >= auction.StartingPrice;
        }

        public async Task<BidDb?> PlaceBidAsync(BidCreateVM bidVm, ClaimsPrincipal user)
        {
            var userId = _userManager.GetUserId(user);
            var userEmail = _userManager.GetUserName(user);
            if (userId == null || userEmail == null) return null;
            var auction = await _auctionPersistence.GetAuctionDetailsAsync(bidVm.AuctionId);
            if (auction == null) return null;
            var bids = await _bidPersistence.GetBidsForAuctionAsync(bidVm.AuctionId);
            var currentHighestBidAmount = bids.Any() ? bids.Max(b => b.Amount) : 0;
            if (bidVm.Amount < auction.StartingPrice || bidVm.Amount <= currentHighestBidAmount)
            {
                return null; 
            }
            var bid = _mapper.Map<BidDb>(bidVm);
            bid.UserId = userId;
            bid.UserEmail = userEmail;
            bid.BidDate = DateTime.Now;
            return await _bidPersistence.PlaceBidAsync(bid);
        }
    }
}
