using MediaCore.Domain.Categories;
using MediaCore.Domain.Common;

namespace MediaCore.Domain.News;

public class NewsCategory : Entity
{
    public ICollection<News> News { get; set; } = null!;
    public ICollection<Category> Categories { get; set; } = null!;
}
