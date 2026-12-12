using MediaCore.Domain.Common;
using MediaCore.Errors;

namespace MediaCore.Domain.News;

#pragma warning disable MA0049 // News is intentionally both the feature namespace and entity name.
public class News : Entity
{
    public string Title { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    private readonly List<NewsCategory> _categories = [];

    public IReadOnlyCollection<NewsCategory> Categories =>
        _categories.AsReadOnly();

    private News() { }

    public static Result<News> Create(string? title, string? content)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return Error.Validation("News.Title.Required", "O título é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return Error.Validation("News.Content.Required", "O conteúdo é obrigatório.");
        }

        return new News { Title = title, Content = content };
    }

    public void AddCategory(Guid categoryId)
    {
        if (_categories.Exists(x => x.CategoryId == categoryId))
        {
            return;
        }

        _categories.Add(new NewsCategory(categoryId));
    }
}
#pragma warning restore MA0049
