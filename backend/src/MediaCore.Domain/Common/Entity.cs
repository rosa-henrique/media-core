namespace MediaCore.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    protected Entity(Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        CreatedAt = DateTimeOffset.UtcNow;
    }
}
