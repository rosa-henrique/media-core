using MediaCore.Domain.Categories;
using MediaCore.Domain.News;
using MediaCore.Domain.Videos;
using MediaCore.Errors;

namespace MediaCore.UnitTests;

public sealed class DomainCreationTests
{
    [Fact]
    public void CreatedEntitiesHaveUtcCreationTimeAndValues()
    {
        var before = DateTimeOffset.UtcNow;

        var news = GetValue(News.Create("Title", "Content"));
        var category = GetValue(Category.Create("Name", "Description"));
        var video = GetValue(Video.Create("Title", "Description", "https://example.com/video"));

        var after = DateTimeOffset.UtcNow;
        Assert.All(new[] { news.CreatedAt, category.CreatedAt, video.CreatedAt }, createdAt =>
        {
            Assert.Equal(TimeSpan.Zero, createdAt.Offset);
            Assert.InRange(createdAt, before, after);
        });
        Assert.All(new[] { news.Id, category.Id, video.Id }, id => Assert.NotEqual(Guid.Empty, id));
        Assert.Equal("Content", news.Content);
        Assert.Equal("Name", category.Name);
        Assert.Equal("https://example.com/video", video.Url);
        Assert.Equal("Description", video.Description);
    }

    [Fact]
    public void FactoriesRejectMissingRequiredValues()
    {
        AssertValidation(News.Create(null, "Content"), "News.Title.Required");
        AssertValidation(News.Create("Title", " "), "News.Content.Required");
        AssertValidation(Category.Create("", "Description"), "Category.Name.Required");
        AssertValidation(Category.Create("Name", null), "Category.Description.Required");
        AssertValidation(Video.Create(" ", "Description", "Url"), "Video.Title.Required");
        AssertValidation(Video.Create("Title", "", "Url"), "Video.Description.Required");
        AssertValidation(Video.Create("Title", "Description", null), "Video.Url.Required");
    }

    [Fact]
    public void AddingCategoryTwiceDoesNotDuplicateAssociations()
    {
        var news = GetValue(News.Create("Title", "Content"));
        var video = GetValue(Video.Create("Title", "Description", "Url"));
        var categoryId = Guid.NewGuid();

        news.AddCategory(categoryId);
        news.AddCategory(categoryId);
        video.AddCategory(categoryId);
        video.AddCategory(categoryId);

        Assert.Equal(categoryId, Assert.Single(news.Categories).CategoryId);
        Assert.Equal(categoryId, Assert.Single(video.Categories).CategoryId);
    }

    private static TValue GetValue<TValue>(Result<TValue> result) where TValue : class =>
        Assert.IsType<TValue>(result.Resolve(value => (TValue?)value, _ => null));

    private static void AssertValidation<TValue>(Result<TValue> result, string code)
    {
        var errors = result.Resolve(_ => (IReadOnlyList<Error>?)null, failure => failure);
        Assert.NotNull(errors);
        var error = Assert.Single(errors);
        Assert.Equal(code, error.Code);
        Assert.Equal(ErrorType.Validation, error.Type);
        Assert.False(string.IsNullOrWhiteSpace(error.Description));
    }
}
