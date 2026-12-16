using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectApp.Core;
using ProjectApp.Core.Interfaces;
using ProjectApp.Models;

namespace ProjectApp.Controllers
{
    [Authorize]
    public class AuctionsController : Controller
    { 
        private IAuctionService _auctionService;

        public AuctionsController(IAuctionService auctionService)
        {
            this._auctionService = auctionService;
        }
        // GET: AuctionController
        public ActionResult Index()
        {
            List<Auction> auctions = _auctionService.GetAllActiveAuctions();
            
            List<AuctionVm> auctionVms = new List<AuctionVm>();
            foreach (Auction a in auctions)
                auctionVms.Add(AuctionVm.FromAuction(a));
            
            return View(auctionVms);
        }

        // GET: AuctionController/Details/5
        public ActionResult Details(int id)
        {
            try
            {
                Auction auction = _auctionService.GetById(id);
                if (auction == null) return BadRequest();

                AuctionDetailsVm detailsvm = AuctionDetailsVm.FromAuction(auction);
                return View(detailsvm);
            }
            catch (DataException ex)
            {
                return BadRequest();
            }
        }
        
        // GET: AuctionController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AuctionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateAuctionVm createAuctionVm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string title = createAuctionVm.Title;
                    string userName = User.Identity.Name;
                    float startingPrice = (float) createAuctionVm.StartingPrice!;
                    string description = createAuctionVm.Description;
                    DateTime endTime = createAuctionVm.EndTime;
                    _auctionService.AddAuction(userName, title, description, startingPrice, endTime);
                    return RedirectToAction("Index");
                }
                return View(createAuctionVm);
            }
            catch(DataException ex)
            {
                return View(createAuctionVm);
            }
        }
        
        [Authorize]
        [HttpGet]
        public IActionResult EditDescription(int id)
        {
            var auction = _auctionService.GetAuctionNoBids(id);

            if (auction == null)
                return NotFound();

            if (auction.UserName != User.Identity!.Name)
                return BadRequest();

            var vm = new EditDescriptionVm
            {
                Description = auction.Description
            };

            return View(vm);
        }
        
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditDescription(int id, EditDescriptionVm vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            bool updated = _auctionService.UpdateDescription(
                id,
                User.Identity.Name,
                vm.Description
            );

            if (!updated)
                return BadRequest();

            return RedirectToAction("Details", new { id });
        }
        
        [HttpGet]
        public IActionResult AddBid(int id)
        {
            try
            {
                Auction auction = _auctionService.GetById(id);

                if (auction.UserName == User.Identity?.Name)
                    return BadRequest();

                if (!auction.IsActive())
                    return BadRequest();

                return View(new AddBidVm
                {
                    HighestBid = auction.HighestBid
                });
            }
            catch (DataException)
            {
                return NotFound();
            }
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddBid(int id, AddBidVm vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            string? userName = User.Identity?.Name;

            if (string.IsNullOrEmpty(userName))
                return Challenge();

            try
            {
                _auctionService.AddBid(id, userName, vm.Amount!.Value);

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(vm);
            }
            catch (DataException)
            {
                return NotFound();
            }
        }
        
        [HttpGet]
        public IActionResult CurrentBiddedAuctions()
        {
            string? userName = User.Identity?.Name;

            if (string.IsNullOrEmpty(userName))
                return Challenge();

            var auctions = _auctionService.GetActiveBiddedAuctions(userName);

            var models = auctions
                .Select(a => AuctionVm.FromAuction(a))
                .ToList();

            ViewData["ListHeading"] = "Current bidded auctions";

            return View("Index", models);
        }
        
        [HttpGet]
        public IActionResult WonAuctions()
        {
            string? userName = User.Identity?.Name;

            if (string.IsNullOrEmpty(userName))
                return Challenge();

            var auctions = _auctionService.GetWonAuctions(userName);

            var models = auctions
                .Select(a => AuctionVm.FromAuction(a))
                .ToList();

            ViewData["ListHeading"] = "Won auctions";

            return View("Index", models);
        }
        /*
        // GET: AuctionController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AuctionController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AuctionController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AuctionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }*/
    }
}
