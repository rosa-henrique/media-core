namespace MediaCore.Domain.News;

public class NewsCategory
{
    public Guid NewsId { get; private set; }
    public Guid CategoryId { get; private set; }

    private NewsCategory() { }

    internal NewsCategory(Guid categoryId)
    {
        CategoryId = categoryId;
    }
}
