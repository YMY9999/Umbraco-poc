using Umbraco.Cms.Web.Common.PublishedModels;

namespace POC.Models;

// Works for every page type that uses the "Article Content" composition (news and events).
public static class ArticleExtensions
{
    public static CardViewModel ToCard(this IArticleContent article) => new(
        article.Name,
        article.Url(),
        article.MainImage?.GetCropUrl(width: 600, height: 340),
        article.Summary,
        // Events show the day they happen. Everything else shows the day it was published.
        article is EventItem eventItem ? eventItem.EventDate : article.PublishedDate);

    public static FeaturedSlide ToSlide(this IArticleContent article) => new(
        article.Name,
        article.Url(),
        article.MainImage?.GetCropUrl(width: 1600, height: 600));

    public static IEnumerable<FeaturedSlide> LatestSlides(this IEnumerable<IArticleContent> articles, int count) =>
        articles.OrderByDescending(x => x.PublishedDate).Take(count).Select(x => x.ToSlide());
}
