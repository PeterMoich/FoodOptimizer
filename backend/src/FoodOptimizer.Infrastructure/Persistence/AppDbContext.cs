using FoodOptimizer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodOptimizer.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    public DbSet<Recipe> Recipes => Set<Recipe>();

    public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();

    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.ToTable("Ingredients", t =>
                t.HasCheckConstraint("CK_Ingredients_QuantityAvailable", "[QuantityAvailable] >= 0"));
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(i => i.Name).IsUnique();
            entity.HasData(SeedData.Ingredients);
        });

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.ToTable("Recipes", t =>
                t.HasCheckConstraint("CK_Recipes_Feeds", "[Feeds] > 0"));
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Name).HasMaxLength(100).IsRequired();
            entity.Property(r => r.Icon).HasMaxLength(50).IsRequired();
            entity.HasIndex(r => r.Name).IsUnique();
            entity.HasData(SeedData.Recipes);
        });

        modelBuilder.Entity<RecipeIngredient>(entity =>
        {
            entity.ToTable("RecipeIngredients", t =>
                t.HasCheckConstraint("CK_RecipeIngredients_Quantity", "[Quantity] > 0"));
            entity.HasKey(ri => new { ri.RecipeId, ri.IngredientId });

            entity.HasOne(ri => ri.Recipe)
                .WithMany(r => r.RecipeIngredients)
                .HasForeignKey(ri => ri.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ri => ri.Ingredient)
                .WithMany(i => i.RecipeIngredients)
                .HasForeignKey(ri => ri.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(SeedData.RecipeIngredients);
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.HasIndex(u => u.Username).IsUnique();
        });
    }
}
