using Microsoft.AspNetCore.Mvc;
using PartsUnlimitedWebsite.Models;
using PartsUnlimitedWebsite.Repositories;
using Microsoft.EntityFrameworkCore;

namespace PartsUnlimitedWebsite.ViewComponents
{
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly IRepository<Category> _categoryRepository;

        public CategoryMenuViewComponent(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return View(categories);
        }
    }
}