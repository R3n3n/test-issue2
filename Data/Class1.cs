using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Data;

public class ApplicationDbContext: IdentityDbContext
{
  public DbSet<TenantApp> TenantApps { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<TenantApp>()
            .HasIndex(x => x.Name)
            .IsUnique();

        builder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();
    }
    }

