using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotographyWeb.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PhotographyWeb.Pages
{
    public class ServiceDetailsModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public ServiceDetailsModel(
            IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public PhotographyService Service { get; private set; }
            = null!;

        public IReadOnlyList<string> GalleryImages { get; private set; }
            = Array.Empty<string>();

        public bool HasGalleryPhotos { get; private set; }

        private static readonly HashSet<string> AllowedExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp",
                ".avif"
            };

        public IActionResult OnGet(string? id)
        {
            // Find selected service from shared catalog

            var service = PhotographyServiceCatalog.FindById(id);

            if (service == null)
            {
                return NotFound();
            }

            Service = service;

            // Read gallery folder for selected service

            string galleryPath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "services",
                Service.Id
            );

            if (Directory.Exists(galleryPath))
            {
                GalleryImages = Directory
                    .EnumerateFiles(galleryPath)
                    .Where(file =>
                        AllowedExtensions.Contains(
                            Path.GetExtension(file)
                        )
                    )
                    .OrderBy(
                        file => Path.GetFileName(file),
                        StringComparer.OrdinalIgnoreCase
                    )
                    .Select(file =>
                        $"/images/services/{Service.Id}/" +
                        Uri.EscapeDataString(Path.GetFileName(file))
                    )
                    .ToList();
            }

            HasGalleryPhotos = GalleryImages.Count > 0;

            // Use existing service cover if gallery is empty

            if (!HasGalleryPhotos)
            {
                GalleryImages = new[] { Service.Image };
            }

            return Page();
        }
    }
}