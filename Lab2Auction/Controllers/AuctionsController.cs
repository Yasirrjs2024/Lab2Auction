// AuctionsController.cs
using AutoMapper;
using Lab2Auction.Areas.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Lab2Auction.Services;
using Lab2Auction.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
namespace Lab2Auction.Controllers
{
    [Authorize]
    public class AuctionsController : Controller
    {
        private readonly IAuctionService _auctionService;
        private readonly IMapper _mapper;
        private readonly UserManager<AccountUser> _userManager;

        public AuctionsController(IAuctionService auctionService, IMapper mapper, UserManager<AccountUser> userManager)
        {
            _auctionService = auctionService;
            _mapper = mapper;
            _userManager = userManager;
        }

        // GET: Auctions / list ongoing auctions        
        public async Task<IActionResult> Index()
        {
            var ongoingAuctions = await _auctionService.GetOngoingAuctionsAsync();
            ViewData["Title"] = "Browse Auctions";
            return View(ongoingAuctions);
        }

        // GET: Auctions / details / 5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var auction = await _auctionService.GetAuctionDetailsAsync(id.Value);
            if (auction == null)
            {
                return NotFound();
            }
            // Map AuctionDb to AuctionDetailVM
            var auctionDetailVm = _mapper.Map<AuctionDetailVM>(auction);
            return View(auctionDetailVm);
        }

        // GET: Auctions/Create        
        public IActionResult Create()
        {
            return View();
        }

        // POST: Auctions/Create        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuctionCreateVM auctionVm)
        {
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                var userEmail = _userManager.GetUserName(User);
                await _auctionService.CreateAuctionAsync(auctionVm, userId, userEmail);
                return RedirectToAction(nameof(Index));
            }
            return View(auctionVm);
        }

        // GET: Auctions/MyAuctions
        public async Task<IActionResult> MyAuctions()
        {
            var userId = _userManager.GetUserId(User);
            ViewData["Title"] = "My Auctions";
            var myAuctions = await _auctionService.GetAuctionsByUserIdAsync(userId);
            return View("Index", myAuctions);
        }

        // GET: Auctions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var auction = await _auctionService.GetAuctionDetailsAsync(id.Value);
            if (auction == null || auction.UserId != _userManager.GetUserId(User))
            {
                return NotFound();
            }
            if (auction.EndDate <= DateTime.Now)
            {
                return Forbid();
            }
            return View(new AuctionEditVM { Id = auction.Id, Description = auction.Description });
        }

        // POST: Auctions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AuctionEditVM auctionVm)
        {
            if (id != auctionVm.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                var success = await _auctionService.UpdateAuctionAsync(auctionVm, _userManager.GetUserId(User));
                if (!success)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(auctionVm);
        }

        // GET: Auctions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var auction = await _auctionService.GetAuctionDetailsAsync(id.Value);
            if (auction == null)
            {
                return NotFound();
            }
            // Only the owner of the auction should be able to delete it
            if (auction.UserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }
            var auctionDeleteVm = _mapper.Map<AuctionDeleteVM>(auction);
            return View(auctionDeleteVm);
        }

        // POST: Auctions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var success = await _auctionService.DeleteAuctionAsync(id, userId);
            if (!success)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Auctions/WonAuctions
        public async Task<IActionResult> WonAuctions()
        {
            var userId = _userManager.GetUserId(User);
            ViewData["Title"] = "Won Auctions";
            var wonAuctions = await _auctionService.GetWonAuctionsByUserIdAsync(userId);
            return View("Index", wonAuctions);
        }
    }
}
