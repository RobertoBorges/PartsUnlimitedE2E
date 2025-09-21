using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PartsUnlimitedWebsite.Services;

namespace PartsUnlimitedWebsite.Controllers
{
    [AllowAnonymous]
    public class SearchController : Controller
    {
        private readonly IProductSearchService _searchService;

        public SearchController(IProductSearchService searchService)
        {
            _searchService = searchService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                ViewBag.SearchQuery = "";
                return View(new List<PartsUnlimitedWebsite.Models.Product>());
            }

            ViewBag.SearchQuery = q;
            var searchResults = await _searchService.SearchAsync(q);
            
            return View(searchResults);
        }
    }
}