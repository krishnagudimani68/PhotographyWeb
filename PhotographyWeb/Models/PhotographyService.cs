using System;
using System.Collections.Generic;
using System.Linq;

namespace PhotographyWeb.Models;

public record PhotographyService(
    string Id,
    string Image,
    string Title,
    string Description,
    string Icon,
    string Price,
    IReadOnlyList<string> Features
);

public static class PhotographyServiceCatalog
{
    public static IReadOnlyList<PhotographyService> All { get; } =
        Array.AsReadOnly(new PhotographyService[]
        {
            new(
                "cinematic",
                "/images/cinematic.jpeg",
                "Cinematic Photography",
                "Movie-style storytelling visuals with dramatic effects.",
                "🎬",
                "₹14,999",
                Array.AsReadOnly(new[]
                {
                    "⏱️ 2-3 Hour Shoot",
                    "🖼️ 30 Edited Cinematic Photos",
                    "🎨 Creative Direction & Styling",
                    "✨ Premium Color Grading",
                    "🌐 Private Online Gallery Access"
                })
            ),
            new(
                "studio",
                "/images/studio.jpg",
                "Studio Photography",
                "Professional indoor shoots with perfect lighting.",
                "📸",
                "₹2,999",
                Array.AsReadOnly(new[]
                {
                    "⏱️ 1 Hour Studio Session",
                    "💡 Professional Studio Lighting",
                    "🖼️ 15 Premium Edited Photos",
                    "🎭 Multiple Backdrop Choices",
                    "💾 High-Resolution Digital Prints"
                })
            ),
            new(
                "model",
                "/images/model.jpeg",
                "Model Shoots",
                "Build your portfolio with creative concepts.",
                "👤",
                "₹7,999",
                Array.AsReadOnly(new[]
                {
                    "⏱️ 2 Hour Shoot",
                    "🖼️ 25 Premium Edited Photos",
                    "👗 Multiple Outfit Changes Allowed",
                    "💼 Portfolio-Ready Comp-Card Images",
                    "📱 Social Media Optimization Crop"
                })
            ),
            new(
                "wedding",
                "/images/wedding.jpeg",
                "Wedding Photography",
                "Capture every special moment of your big day.",
                "💍",
                "₹49,999",
                Array.AsReadOnly(new[]
                {
                    "⏱️ Full-Day Coverage (8-10 Hours)",
                    "🖼️ 300+ Custom Edited Photos",
                    "👑 Exclusive Bride & Groom Portraits",
                    "👨‍👩‍👧 Comprehensive Family Photography",
                    "🌐 Secure Online Presentation Gallery"
                })
            ),
            new(
                "prewedding",
                "/images/prewedding.jpeg",
                "Pre-Wedding Shoots",
                "Romantic and cinematic couple shoots.",
                "❤️",
                "₹29,999",
                Array.AsReadOnly(new[]
                {
                    "⏱️ 4-5 Hour Outdoor Shoot Session",
                    "🖼️ 50 Masterfully Edited Photos",
                    "📍 Up to 2 Scenic Locations",
                    "👗 Up to 3 Outfit Dynamic Changes",
                    "🛸 Cinematic Drone Shots (Optional)"
                })
            ),
            new(
                "event",
                "/images/event.jpeg",
                "Event Photography",
                "Perfect coverage for all kinds of events.",
                "🎉",
                "₹5,999",
                Array.AsReadOnly(new[]
                {
                    "⏱️ Up to 4 Hours Coverage",
                    "🖼️ 100+ Pro Edited High-Res Photos",
                    "📸 Spontaneous Candid Photography",
                    "👥 Formatted Group & Stage Photos",
                    "⚡ Quick Turnaround Post Delivery"
                })
            )
        });

    public static PhotographyService? FindById(string? id) =>
        All.FirstOrDefault(service =>
            string.Equals(service.Id, id, StringComparison.OrdinalIgnoreCase));
}