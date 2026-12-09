using MediaCore.Domain.Common;

namespace MediaCore.Domain.Categories;

public class Category : Entity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
}
