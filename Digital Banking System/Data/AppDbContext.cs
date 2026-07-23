using Digital_Banking_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Digital_Banking_System.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<Accounts> Accounts { get; set; }
        public DbSet<Transactions> Transactions { get; set; }
        public DbSet<Permissions> Permissions { get; set; }
        public DbSet<RefreshTokens> RefreshTokens { get; set; }
        public DbSet<UserPermissions> UserPermissions { get; set; }
        public DbSet<AuditLogs> AuditLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>().HasMany(a => a.Accounts)
                .WithOne(u => u.User).HasForeignKey(a => a.UserId);
            modelBuilder.Entity<Users>()
                .HasMany(u => u.RefreshTokens)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Transactions>().HasOne(t => t.SenderAccount)
                .WithMany(a => a.SentTransactions).HasForeignKey(t => t.SenderAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Transactions>().HasOne(t => t.ReceiverAccount)
                .WithMany(a => a.ReceivedTransactions).HasForeignKey(t => t.ReceiverAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<UserPermissions>()
                    .HasKey(up => new
                    {
                        up.UserId,
                        up.PermissionId
                    });


            modelBuilder.Entity<UserPermissions>()
                .HasOne(up => up.User)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(up => up.UserId);


            modelBuilder.Entity<UserPermissions>()
                .HasOne(up => up.Permission)
                .WithMany(p => p.UserPermissions)
                .HasForeignKey(up => up.PermissionId);
            modelBuilder.Entity<AuditLogs>()
                .HasOne(a => a.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Accounts>()
                .Property(a => a.AccountNumber)
                .HasMaxLength(20);
            modelBuilder.Entity<Accounts>()
                .HasIndex(x => x.AccountNumber)
                .IsUnique();
        }
    }
}
