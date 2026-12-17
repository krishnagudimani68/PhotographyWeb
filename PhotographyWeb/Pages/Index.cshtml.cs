using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotographyWeb.Models;
using System.Collections.Generic;

namespace PhotographyWeb.Pages
{
    public class IndexModel : PageModel
    {
        public IReadOnlyList<PhotographyService> Services
            => PhotographyServiceCatalog.All;

        public void OnGet()
        {
        }
    }
}