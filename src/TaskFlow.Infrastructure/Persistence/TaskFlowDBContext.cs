using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Identity;

namespace TaskFlow.Infrastructure.Persistence;

public class TaskFlowDBContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    public TaskFlowDBContext(
        DbContextOptions<TaskFlowDBContext> options
    ) : base(options) {}


    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating( ModelBuilder modelBuilder )
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>().ToTable("Users");

        modelBuilder.Entity<IdentityRole<int>>().ToTable("Roles");

        modelBuilder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");

        modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");

        modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins");

        modelBuilder.Entity<IdentityUserToken<int>>().ToTable("UserTokens");

        modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("Tasks");

            entity.HasKey(task => task.Id);

            entity.Property(task => task.Id).HasColumnName("Id");
            
            entity.Property(task => task.Title).HasColumnName("Title").HasMaxLength(2000).IsRequired();

            entity.Property(task => task.Description).HasColumnName("Description").HasMaxLength(2000).IsRequired();

            entity.Property(task => task.IsCompleted).HasColumnName("IsCompleted").IsRequired();

            entity.Property(task => task.CreatedAt).HasColumnName("CreatedAt").IsRequired();

            entity.Property(task => task.UpdatedAt).HasColumnName("UpdatedAt");

            entity.Property(task => task.UserId).HasColumnName("UserId");

            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(task => task.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}