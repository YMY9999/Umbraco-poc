using Umbraco.Cms.Web.Common.PublishedModels;

namespace POC.Models;

// Works for every page type that uses the "Carousel Settings" composition (home, news and events listings).
public static class CarouselExtensions
{
    private const int DefaultSlideCount = 4;

    // 0 when the editor turned the carousel off, and 4 when the number was left empty.
    public static int SlideCount(this ICarouselSettings settings) =>
        !settings.ShowCarousel ? 0
        : settings.NumberOfSlides > 0 ? settings.NumberOfSlides
        : DefaultSlideCount;
}
