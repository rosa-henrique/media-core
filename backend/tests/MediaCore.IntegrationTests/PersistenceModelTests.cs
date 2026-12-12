using MediaCore.Domain.Categories;
using MediaCore.Domain.News;
using MediaCore.Domain.Users;
using MediaCore.Domain.Videos;
using MediaCore.Errors;
using MediaCore.Infrastructure;
using MediaCore.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MediaCore.IntegrationTests;

public sealed class PersistenceModelTests
{
    [Fact]
    public void ModelMapsEntitiesAndCategoryRelationships()
    {
        var options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseSqlServer("Server=localhost;Database=mediacore;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ContentDbContext(options);
        var model = context.Model;

        AssertColumns<News>(model, "news", ("Id", "id"), ("Title", "title"), ("Content", "content"), ("CreatedAt", "created_at"));
        AssertColumns<Category>(model, "categories", ("Id", "id"), ("Name", "name"), ("Description", "description"), ("CreatedAt", "created_at"));
        AssertColumns<Video>(model, "videos", ("Id", "id"), ("Title", "title"), ("Description", "description"), ("Url", "url"), ("CreatedAt", "created_at"));
        AssertColumns<NewsCategory>(model, "news_categories", ("NewsId", "news_id"), ("CategoryId", "category_id"));
        AssertColumns<VideoCategory>(model, "video_categories", ("VideoId", "video_id"), ("CategoryId", "category_id"));
        Assert.Equal(typeof(DateTimeOffset), model.FindEntityType(typeof(News))!.FindProperty("CreatedAt")!.ClrType);
        Assert.Equal(typeof(DateTimeOffset), model.FindEntityType(typeof(Category))!.FindProperty("CreatedAt")!.ClrType);
        Assert.Equal(typeof(DateTimeOffset), model.FindEntityType(typeof(Video))!.FindProperty("CreatedAt")!.ClrType);

        AssertJoin(model, typeof(NewsCategory), "NewsId", typeof(News));
        AssertJoin(model, typeof(VideoCategory), "VideoId", typeof(Video));

        string script = context.Database.GenerateCreateScript();
        Assert.Contains("CREATE TABLE [news_categories]", script, StringComparison.Ordinal);
        Assert.Contains("CREATE TABLE [video_categories]", script, StringComparison.Ordinal);
    }

    [Fact]
    public void TextColumnsUseConfiguredLengthsAndUnboundedContent()
    {
        var options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseSqlServer("Server=localhost;Database=mediacore;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ContentDbContext(options);
        var model = context.Model;

        Assert.Equal(200, model.FindEntityType(typeof(News))!.FindProperty(nameof(News.Title))!.GetMaxLength());
        Assert.Equal(200, model.FindEntityType(typeof(Video))!.FindProperty(nameof(Video.Title))!.GetMaxLength());
        Assert.Equal(100, model.FindEntityType(typeof(Category))!.FindProperty(nameof(Category.Name))!.GetMaxLength());
        Assert.Equal(2048, model.FindEntityType(typeof(Video))!.FindProperty(nameof(Video.Url))!.GetMaxLength());
        Assert.Equal("nvarchar(max)", model.FindEntityType(typeof(News))!.FindProperty(nameof(News.Content))!.GetColumnType());
        Assert.Equal("nvarchar(max)", model.FindEntityType(typeof(Category))!.FindProperty(nameof(Category.Description))!.GetColumnType());
        Assert.Equal("nvarchar(max)", model.FindEntityType(typeof(Video))!.FindProperty(nameof(Video.Description))!.GetColumnType());

        string script = context.Database.GenerateCreateScript();
        Assert.Contains("[title] nvarchar(200) NOT NULL", script, StringComparison.Ordinal);
        Assert.Contains("[name] nvarchar(100) NOT NULL", script, StringComparison.Ordinal);
        Assert.Contains("[url] nvarchar(2048) NOT NULL", script, StringComparison.Ordinal);
        Assert.Contains("[content] nvarchar(max) NOT NULL", script, StringComparison.Ordinal);
        Assert.Contains("[description] nvarchar(max) NOT NULL", script, StringComparison.Ordinal);
    }

    [Fact]
    public void TrackingAssociationsSetsParentKeys()
    {
        var options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseSqlServer("Server=localhost;Database=mediacore;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ContentDbContext(options);
        var category = GetValue(Category.Create("Name", "Description"));
        var news = GetValue(News.Create("Title", "Content"));
        var video = GetValue(Video.Create("Title", "Description", "Url"));
        news.AddCategory(category.Id);
        video.AddCategory(category.Id);

        context.AddRange(category, news, video);
        context.ChangeTracker.DetectChanges();

        Assert.Equal(news.Id, Assert.Single(news.Categories).NewsId);
        Assert.Equal(video.Id, Assert.Single(video.Categories).VideoId);
    }

    [Fact]
    public void TrackingAssociationsFixesUpReadOnlyCollections()
    {
        var options = new DbContextOptionsBuilder<ContentDbContext>()
            .UseSqlServer("Server=localhost;Database=mediacore;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ContentDbContext(options);
        var news = GetValue(News.Create("Title", "Content"));
        var video = GetValue(Video.Create("Title", "Description", "Url"));
        var otherNews = GetValue(News.Create("Other", "Content"));
        var otherVideo = GetValue(Video.Create("Other", "Description", "Url"));
        var categoryId = Guid.NewGuid();
        otherNews.AddCategory(categoryId);
        otherVideo.AddCategory(categoryId);
        var newsCategory = Assert.Single(otherNews.Categories);
        var videoCategory = Assert.Single(otherVideo.Categories);
        context.Entry(newsCategory).Property(category => category.NewsId).CurrentValue = news.Id;
        context.Entry(videoCategory).Property(category => category.VideoId).CurrentValue = video.Id;

        context.AttachRange(news, video);
        context.AttachRange(newsCategory, videoCategory);

        Assert.Same(newsCategory, Assert.Single(news.Categories));
        Assert.Same(videoCategory, Assert.Single(video.Categories));
    }

    [Fact]
    public void ContextsUseSeparateConnectionsAndModels()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["ConnectionStrings:contentdb"] = "Server=localhost;Database=content_test;Trusted_Connection=True;TrustServerCertificate=True",
            ["ConnectionStrings:managementdb"] = "Server=localhost;Database=management_test;Trusted_Connection=True;TrustServerCertificate=True",
        });
        builder.AddDatabaseContexts();
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        var content = scope.ServiceProvider.GetRequiredService<ContentDbContext>();
        var management = scope.ServiceProvider.GetRequiredService<ManagementDbContext>();

        Assert.Equal("content_test", content.Database.GetDbConnection().Database);
        Assert.Equal("management_test", management.Database.GetDbConnection().Database);
        Assert.NotNull(content.Model.FindEntityType(typeof(News)));
        Assert.NotNull(management.Model.FindEntityType(typeof(User)));
        Assert.Null(management.Model.FindEntityType(typeof(News)));
        Assert.Null(content.Model.FindEntityType(typeof(User)));
    }

    [Fact]
    public void ManagementMapsUserAndUniqueCaseInsensitiveEmail()
    {
        var options = new DbContextOptionsBuilder<ManagementDbContext>()
            .UseSqlServer("Server=localhost;Database=mediacore_management;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ManagementDbContext(options);
        var model = context.Model;
        AssertColumns<User>(model, "users", ("Id", "id"), ("Name", "name"), ("Email", "email"), ("CreatedAt", "created_at"));
        var user = model.FindEntityType(typeof(User))!;
        Assert.Equal(200, user.FindProperty(nameof(User.Name))!.GetMaxLength());
        Assert.Equal(320, user.FindProperty(nameof(User.Email))!.GetMaxLength());
        Assert.True(Assert.Single(user.GetIndexes(), index =>
            string.Equals(index.Properties.Single().Name, nameof(User.Email), StringComparison.Ordinal)).IsUnique);

        string script = context.Database.GenerateCreateScript();
        Assert.Contains("[email] nvarchar(320) COLLATE Latin1_General_100_CI_AS_SC NOT NULL", script, StringComparison.Ordinal);
        Assert.Contains("[password_hash] nvarchar(512) NOT NULL", script, StringComparison.Ordinal);
        Assert.Contains("CREATE UNIQUE INDEX", script, StringComparison.Ordinal);
    }

    private static TValue GetValue<TValue>(Result<TValue> result) where TValue : class =>
        Assert.IsType<TValue>(result.Resolve(value => (TValue?)value, _ => null));

    private static void AssertColumns<TEntity>(IModel model, string table, params (string Property, string Column)[] columns)
    {
        var entity = model.FindEntityType(typeof(TEntity))!;
        Assert.Equal(table, entity.GetTableName());
        Assert.Equal(columns.Length, entity.GetProperties().Count());
        var tableIdentifier = StoreObjectIdentifier.Table(table, entity.GetSchema());
        foreach (var (property, column) in columns)
        {
            Assert.Equal(column, entity.FindProperty(property)!.GetColumnName(tableIdentifier));
        }
    }

    private static void AssertJoin(IModel model, Type joinType, string parentKey, Type parentType)
    {
        var join = model.FindEntityType(joinType)!;
        Assert.Equal(new[] { parentKey, "CategoryId" }, join.FindPrimaryKey()!.Properties.Select(property => property.Name), StringComparer.Ordinal);
        var parent = Assert.Single(join.GetForeignKeys(), key => key.PrincipalEntityType.ClrType == parentType);
        var category = Assert.Single(join.GetForeignKeys(), key => key.PrincipalEntityType.ClrType == typeof(Category));
        Assert.Equal(DeleteBehavior.Cascade, parent.DeleteBehavior);
        Assert.Equal(DeleteBehavior.Restrict, category.DeleteBehavior);
    }
}
