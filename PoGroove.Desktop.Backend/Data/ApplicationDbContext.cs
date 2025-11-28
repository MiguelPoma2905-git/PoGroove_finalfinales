using Microsoft.EntityFrameworkCore;
using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<OtpCode> OtpCodes { get; set; }
        public DbSet<MusicFile> MusicFiles { get; set; }
        public DbSet<AlbumReview> AlbumReviews { get; set; }
        public DbSet<PlayStat> PlayStats { get; set; }
        public DbSet<EqualizerPreset> EqualizerPresets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
                
                entity.Property(u => u.Username)
                    .IsRequired()
                    .HasMaxLength(50);
                    
                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(100);
                    
                entity.Property(u => u.PasswordHash)
                    .IsRequired();
            });

            // OTP Code configuration
            modelBuilder.Entity<OtpCode>(entity =>
            {
                entity.HasIndex(otp => new { otp.UserId, otp.CreatedAt });
                
                entity.Property(otp => otp.Code)
                    .IsRequired()
                    .HasMaxLength(6);
                    
                entity.HasOne(otp => otp.User)
                    .WithMany(u => u.OtpCodes)
                    .HasForeignKey(otp => otp.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Music File configuration
            modelBuilder.Entity<MusicFile>(entity =>
            {
                entity.HasIndex(mf => new { mf.UserId, mf.FilePath }).IsUnique();
                entity.HasIndex(mf => mf.Artist);
                entity.HasIndex(mf => mf.Album);
                entity.HasIndex(mf => mf.Genre);
                
                entity.Property(mf => mf.FilePath)
                    .IsRequired()
                    .HasMaxLength(500);
                    
                entity.Property(mf => mf.Title)
                    .HasMaxLength(255);
                    
                entity.Property(mf => mf.Artist)
                    .HasMaxLength(255);
                    
                entity.Property(mf => mf.Album)
                    .HasMaxLength(255);
                    
                entity.Property(mf => mf.Genre)
                    .HasMaxLength(50);
                    
                entity.HasOne(mf => mf.User)
                    .WithMany(u => u.MusicFiles)
                    .HasForeignKey(mf => mf.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Album Review configuration
            modelBuilder.Entity<AlbumReview>(entity =>
            {
                entity.HasIndex(ar => new { ar.UserId, ar.AlbumName, ar.Artist });
                entity.HasIndex(ar => ar.Rating);
                entity.HasIndex(ar => ar.Genre);
                entity.HasIndex(ar => ar.IsPublished);
                
                entity.Property(ar => ar.AlbumName)
                    .IsRequired()
                    .HasMaxLength(255);
                    
                entity.Property(ar => ar.Artist)
                    .IsRequired()
                    .HasMaxLength(255);
                    
                entity.Property(ar => ar.Genre)
                    .IsRequired()
                    .HasMaxLength(50);
                    
                entity.HasOne(ar => ar.User)
                    .WithMany(u => u.AlbumReviews)
                    .HasForeignKey(ar => ar.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Play Stat configuration
            modelBuilder.Entity<PlayStat>(entity =>
            {
                entity.HasIndex(ps => new { ps.UserId, ps.PlayedAt });
                entity.HasIndex(ps => ps.MusicFileId);
                
                entity.HasOne(ps => ps.User)
                    .WithMany(u => u.PlayStats)
                    .HasForeignKey(ps => ps.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasOne(ps => ps.MusicFile)
                    .WithMany(mf => mf.PlayStats)
                    .HasForeignKey(ps => ps.MusicFileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Equalizer Preset configuration
            modelBuilder.Entity<EqualizerPreset>(entity =>
            {
                entity.HasIndex(ep => new { ep.UserId, ep.Name }).IsUnique();
                
                entity.Property(ep => ep.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                    
                entity.Property(ep => ep.BandsJson)
                    .IsRequired();
                    
                entity.HasOne(ep => ep.User)
                    .WithMany(u => u.EqualizerPresets)
                    .HasForeignKey(ep => ep.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}