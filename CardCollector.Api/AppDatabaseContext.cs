namespace CardCollector.Api;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options) //Also setup user tables
{
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<CollectionItem> Collection => Set<CollectionItem>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Card>().HasIndex(card => new { card.SetCode, card.SetNumber }).IsUnique();

        builder.Entity<CollectionItem>(item =>
        {
            item.HasKey(x => x.ID);

            item.HasOne(x => x.Card).WithMany().HasForeignKey(x => x.CardID);
            item.HasIndex(x => new { x.UserID, x.CardID }).IsUnique();
        });
    }
}