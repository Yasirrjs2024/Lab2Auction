// BidsController.cs
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Lab2Auction.Data;
using Microsoft.AspNetCore.Authorization;
using Lab2Auction.Services;
using Lab2Auction.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Lab2Auction.ViewModels;
namespace Lab2Auction.Controllers
{
    [Authorize]
    public class BidsController : Controller
    {
        private readonly IAuctionService _auctionService;
        private readonly IBidService _bidService;
        private readonly AuctionDbContext _auctionContext;
        private readonly UserManager<AccountUser> _userManager;
        private readonly IMapper _mapper; 

        public BidsController(
            AuctionDbContext auctionContext,
            IBidService bidService,
            UserManager<AccountUser> userManager,
            IAuctionService auctionService,
            IMapper mapper) // Inject IMapper
        {
            _bidService = bidService;
            _auctionService = auctionService;
            _auctionContext = auctionContext;
            _userManager = userManager;
            _mapper = mapper; 
        }

        // GET: Bids
        public async Task<IActionResult> Index()
        {
            var bids = await _bidService.GetAllBidsAsync();
            return View(bids);
        }

        // GET: Bids/MyBids
        public async Task<IActionResult> MyBids()
        {
            ViewData["Title"] = "My Bids";
            var myBids = await _bidService.GetBidsByUserAsync(User);
            return View("Index", myBids);
        }

        // Get: Bids/ListBids
        public async Task<IActionResult> ListBids(int auctionId)
        {
            var bids = await _bidService.GetBidsForAuctionAsync(auctionId);
            var auction = await _auctionService.GetAuctionDetailsAsync(auctionId);
            if (auction == null)
            {
                return NotFound();
            }
            ViewBag.Auction = auction;
            return View(bids);
        }

        // GET: Bids/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var bid = await _bidService.GetBidDetailsAsync(id.Value);
            if (bid == null)
            {
                return NotFound();
            }
            var bidDetailVm = _mapper.Map<BidDetailVM>(bid);
            return View(bidDetailVm);
        }

        // GET: Bids/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var bid = await _bidService.GetBidDetailsAsync(id.Value);
            if (bid == null || bid.UserId != _userManager.GetUserId(User))
            {
                return NotFound();
            }
            var bidDeleteVm = _mapper.Map<BidDeleteVM>(bid); 
            return View(bidDeleteVm); 
        }

        // POST: Bids/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _bidService.DeleteBidAsync(id, User);
            if (!success)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(MyBids));
        }

        // GET: Bids/Create
        public IActionResult Create(int auctionId)
        {
            var canPlaceBid = _bidService.CanUserPlaceBidAsync(auctionId, User).Result;
            if (!canPlaceBid)
            {
                return Forbid();
            }
            var bidCreateVm  = new BidCreateVM { AuctionId = auctionId };
            return View(bidCreateVm);
        }

        // POST: Bids/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Amount, AuctionId")] BidCreateVM bidVm)
        {
            if (ModelState.IsValid)
            {
                var canPlaceBid = await _bidService.CanUserPlaceBidAsync(bidVm.AuctionId, User);
                if (!canPlaceBid)
                {
                    return Forbid();
                }
                var placedBid = await _bidService.PlaceBidAsync(bidVm, User);
                if (placedBid == null)
                {
                    ModelState.AddModelError("Amount",
                        "Your bid must be equal to or higher than the starting price and higher than the current highest bid.");
                    return View(bidVm);
                }
                return RedirectToAction("Details", "Auctions", new { id = bidVm.AuctionId });
            }
            return View(bidVm);
        }
    }
}
