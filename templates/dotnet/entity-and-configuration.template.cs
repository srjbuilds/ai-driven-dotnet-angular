// TEMPLATE — copy into Domain/Entities/<Name>.cs and
// Infrastructure/Persistence/Configurations/<Name>Configuration.cs.
// See .claude/skills/entity-framework/SKILL.md and REFERENCE.md for the
// full worked example this is drawn from.

namespace YourProject.Domain.Entities;

public class ReplaceWithEntityName
{
    public Guid Id { get; private set; }
    // TODO(template): add real properties

    private ReplaceWithEntityName() { } // EF Core materialization

    public static ReplaceWithEntityName Create(/* required fields */)
    {
        return new ReplaceWithEntityName
        {
            Id = Guid.CreateVersion7(),
        };
    }
}

namespace YourProject.Infrastructure.Persistence.Configurations;

public class ReplaceWithEntityNameConfiguration : IEntityTypeConfiguration<ReplaceWithEntityName>
{
    public void Configure(EntityTypeBuilder<ReplaceWithEntityName> builder)
    {
        builder.ToTable("ReplaceWithTableName");
        builder.HasKey(e => e.Id);
        // TODO(template): configure properties, indexes, relationships
    }
}
