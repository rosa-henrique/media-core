using MediaCore.Domain.Common;
using MediaCore.Errors;

namespace MediaCore.Domain.Categories;

public class Category : Entity
{
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;

    private Category() { }

    public static Result<Category> Create(string? name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Error.Validation("Category.Name.Required", "O nome é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            return Error.Validation("Category.Description.Required", "A descrição é obrigatória.");
        }

        return new Category { Name = name, Description = description };
    }
}
