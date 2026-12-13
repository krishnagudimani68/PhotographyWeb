using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace PhotographyWeb.Pages
{
    public class ViewPortfolioModel : PageModel
    {
        private readonly ILogger<ViewPortfolioModel> _logger;

        // Dependency Injection supplies the logger framework on page activation
        public ViewPortfolioModel(ILogger<ViewPortfolioModel> logger)
        {
            _logger = logger;
        }

        // Executes automatically when a user visits or navigates to /ViewPortfolio
        public void OnGet()
        {
            // You can load portfolio data or images here in the future if needed
        }
    }
}