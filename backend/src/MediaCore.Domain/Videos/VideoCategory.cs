namespace MediaCore.Domain.Videos;

public class VideoCategory
{
    public Guid VideoId { get; private set; }
    public Guid CategoryId { get; private set; }

    private VideoCategory() { }

    internal VideoCategory(Guid categoryId)
    {
        CategoryId = categoryId;
    }
}
