using Chat.Api.Domain.Entities;
using Chat.Api.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace Chat.Api.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<SimpleUser> SimpleUsers { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<RoomUser> RoomUsers { get; set; }


    public AppDbContext() { }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        #region MultiLanguageField → jsonb
        var mlfs = GetType().GetProperties()
            .Where(x => x.PropertyType.IsGenericType)
            .Where(x => x.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>))
            .Select(x => x.PropertyType.GetGenericArguments().FirstOrDefault())
            .SelectMany(x => x!.GetProperties())
            .Where(x => x.PropertyType == typeof(MultiLanguageField));

        foreach (var mlf in mlfs)
            modelBuilder
                .Entity(mlf.ReflectedType!)
                .Property(mlf.PropertyType, mlf.Name)
                .HasColumnType("jsonb");
        #endregion

        #region ReferenceModelBase unique index
        var helpers = modelBuilder.Model.GetEntityTypes()
            .Where(x => x.ClrType.BaseType is not null && x.ClrType.BaseType!.IsGenericType &&
                        x.ClrType.BaseType?.GetGenericTypeDefinition() == typeof(ReferenceModelBase<>));

        foreach (var helperType in helpers)
        {
            modelBuilder.Entity(helperType.ClrType)
                .HasIndex(nameof(ReferenceModelBase<long>.Id)).IsUnique();
            modelBuilder.Entity(helperType.ClrType)
                .HasKey(nameof(ReferenceModelBase<long>.Id));
        }
        #endregion
    }

    private void TrackActionsAt()
    {
        var now = DateTime.Now;
        foreach (var entity in ChangeTracker.Entries()
            .Where(x => x.State is EntityState.Added or EntityState.Modified))
        {
            if (entity.State is EntityState.Added)
                entity.Entity.GetType().GetProperty("CreatedAt")?.SetValue(entity.Entity, now);
            entity.Entity.GetType().GetProperty("UpdatedAt")?.SetValue(entity.Entity, now);
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        TrackActionsAt();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        TrackActionsAt();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}
