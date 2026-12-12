using MediaCore.Domain.Common;
using MediaCore.Errors;

namespace MediaCore.Domain.Videos;

public class Video : Entity
{
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string Url { get; private set; } = null!;
    private readonly List<VideoCategory> _categories = [];

    public IReadOnlyCollection<VideoCategory> Categories =>
        _categories.AsReadOnly();

    private Video() { }

    public static Result<Video> Create(string? title, string? description, string? url)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return Error.Validation("Video.Title.Required", "O título é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            return Error.Validation("Video.Description.Required", "A descrição é obrigatória.");
        }

        if (string.IsNullOrWhiteSpace(url))
        {
            return Error.Validation("Video.Url.Required", "A URL é obrigatória.");
        }

        return new Video { Title = title, Description = description, Url = url };
    }

    public void AddCategory(Guid categoryId)
    {
        if (_categories.Exists(x => x.CategoryId == categoryId))
        {
            return;
        }

        _categories.Add(new VideoCategory(categoryId));
    }
}
