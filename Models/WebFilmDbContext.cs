using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;

namespace webfilm.Models;

public partial class WebFilmDbContext : DbContext
{
    public WebFilmDbContext()
    {
    }

    public WebFilmDbContext(DbContextOptions<WebFilmDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Episode> Episodes { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Bookmark> Bookmarks { get; set; }
    public virtual DbSet<Review> Reviews { get; set; } = null!;
    

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Connection string được cấu hình từ appsettings.json thông qua Program.cs
        // Không hardcode connection string ở đây
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Episode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Episodes__3214EC07BBCC4F4E");

            entity.Property(e => e.OrderNum).HasDefaultValue(1);
            entity.Property(e => e.ServerName)
                .HasMaxLength(50)
                .HasDefaultValue("VIP");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasDefaultValue("Full HD");
            entity.Property(e => e.VideoUrl).IsUnicode(false);

            entity.HasOne(d => d.Movie).WithMany(p => p.Episodes)
                .HasForeignKey(d => d.MovieId)
                .HasConstraintName("FK__Episodes__MovieI__6B24EA82");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Genres__3214EC071814F8DB");

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Slug)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Movies__3214EC071869B60F");

            entity.Property(e => e.AverageRating)
                .HasDefaultValue(0.0m)
                .HasColumnType("decimal(3, 1)");
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsSeries).HasDefaultValue(false);
            entity.Property(e => e.PosterUrl)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Slug)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Title).HasMaxLength(250);
            entity.Property(e => e.TrailerUrl)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ViewCount).HasDefaultValue(0);

            entity.HasMany(d => d.Genres)
                .WithMany(p => p.Movies)
                .UsingEntity<MovieGenre>(
                        // Cấu hình nhánh trỏ tới Genre
                        r => r.HasOne(mg => mg.Genre)
                            .WithMany(g => g.MovieGenres)
                            .HasForeignKey(mg => mg.GenreId)
                            .HasConstraintName("FK__MovieGenr__Genre__656C112C"),
                        
                        // Cấu hình nhánh trỏ tới Movie
                        l => l.HasOne(mg => mg.Movie)
                            .WithMany(m => m.MovieGenres)
                            .HasForeignKey(mg => mg.MovieId)
                            .HasConstraintName("FK__MovieGenr__Movie__6477ECF3"),
                        
                        // Cấu hình Khóa chính và Tên bảng
                        j =>
                        {
                            j.HasKey(mg => new { mg.MovieId, mg.GenreId }).HasName("PK__MovieGen__BBEAC44D557F3A44");
                            j.ToTable("MovieGenres"); // Tên bảng trong Database của ông giáo
                        });
        });

        modelBuilder.Entity<Bookmark>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.HasIndex(b => new { b.UserId, b.MovieId }).IsUnique();
            entity.HasOne(b => b.User).WithMany().HasForeignKey(b => b.UserId);
            entity.HasOne(b => b.Movie).WithMany().HasForeignKey(b => b.MovieId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    
}
