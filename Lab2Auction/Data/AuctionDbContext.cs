// AuctionDbContext.cs
using Microsoft.EntityFrameworkCore;
using Lab2Auction.Models;
namespace Lab2Auction.Data;

// Database context class for managing auctions and bids.
public class AuctionDbContext : DbContext
{
    // Constructor to pass DbContext options to the base class.
    public AuctionDbContext(DbContextOptions<AuctionDbContext> options)
        : base(options)
    {
    }

    // DbSet representing the AuctionDb entity in the database.
    public DbSet<AuctionDb> Auction { get; set; } = default!;

    // DbSet representing the BidDb entity in the database.
    public DbSet<BidDb> Bid { get; set; } = default!;

    // Configures the entity relationships and behaviors.
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure the relationship between BidDb and AuctionDb entities
        builder.Entity<BidDb>()
            .HasOne(b => b.Auction)    // Each BidDb is associated with a single AuctionDb
            .WithMany(a => a.Bids)     // An AuctionDb can have many Bids
            .HasForeignKey(b => b.AuctionId) // Foreign key relationship
            .OnDelete(DeleteBehavior.Cascade); // Cascade delete: deleting an AuctionDb deletes its Bids
    }
}