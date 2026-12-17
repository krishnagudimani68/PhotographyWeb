using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotographyWeb.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PhotographyWeb.Pages;

public class ViewPortfolioModel : PageModel
{
    private readonly IWebHostEnvironment _environment;

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp",
            ".avif"
        };

    public ViewPortfolioModel(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    // Photography Services
    public IReadOnlyList<PhotographyService> Services => PhotographyServiceCatalog.All;

    // Portfolio Photo Model
    public record PortfolioPhoto(string Category, string Url, string Alt);

    public List<PortfolioPhoto> Photos { get; private set; } = new();

    public void OnGet()
    {
        Photos.Clear();
        LoadServicePhotos();
    }

    // Load Service Photographs
    private void LoadServicePhotos()
    {
        foreach (var service in Services)
        {
            var folderPath = Path.Combine(
                _environment.WebRootPath, "images", "services", service.Id);

            var files = Directory.Exists(folderPath)
                ? Directory.EnumerateFiles(folderPath)
                    .Where(IsSupportedImage)
                    .OrderBy(file => Path.GetFileName(file), StringComparer.OrdinalIgnoreCase)
                    .ToArray()
                : Array.Empty<string>();

            for (int i = 0; i < files.Length; i++)
            {
                var fileName = Uri.EscapeDataString(Path.GetFileName(files[i]));

                Photos.Add(new PortfolioPhoto(
                    service.Id,
                    $"~/images/services/{service.Id}/{fileName}",
                    $"{service.Title} - Photograph {i + 1}"
                ));
            }

            // Use Cover Image If Gallery Is Empty
            if (files.Length == 0)
            {
                var coverPath = Path.Combine(
                    _environment.WebRootPath, service.Image.TrimStart('/'));

                if (System.IO.File.Exists(coverPath))
                {
                    Photos.Add(new PortfolioPhoto(
                        service.Id,
                        "~" + service.Image,
                        service.Title
                    ));
                }
            }
        }
    }

    // Validate Image Extension
    private static bool IsSupportedImage(string file) =>
        AllowedExtensions.Contains(Path.GetExtension(file));
}