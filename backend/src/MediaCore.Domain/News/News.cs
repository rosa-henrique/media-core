using MediaCore.Domain.Common;

namespace MediaCore.Domain.News;

#pragma warning disable MA0049 // News is intentionally both the feature namespace and entity name.
public class News : Entity
{
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
}
#pragma warning restore MA0049
