using Microsoft.EntityFrameworkCore;
using DocTruyen.Models;

namespace DocTruyen.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<TacGia> TacGia { get; set; }
        public DbSet<Loai> Loai { get; set; }
        public DbSet<Truyen> Truyen { get; set; }
        public DbSet<Chap> Chap { get; set; }
        public DbSet<TruyenLoai> Truyen_Loai { get; set; }
        public DbSet<ReadingHistory> ReadingHistories { get; set; }
        public DbSet<Favorite> Favorites { get; set; }

        // --- New tables ---
        public DbSet<NhomDich> NhomDich { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<PurchasedChapter> PurchasedChapters { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình Unicode cho các cột string
            modelBuilder.Entity<Truyen>().Property(t => t.Ten).IsUnicode(true);
            modelBuilder.Entity<Truyen>().Property(t => t.Anh).IsUnicode(true);
            modelBuilder.Entity<Truyen>().Property(t => t.MoTa).IsUnicode(true);
            modelBuilder.Entity<TacGia>().Property(tg => tg.Ten).IsUnicode(true);
            modelBuilder.Entity<TacGia>().Property(tg => tg.TieuSu).IsUnicode(true);
            modelBuilder.Entity<TacGia>().Property(tg => tg.AnhDaiDien).IsUnicode(true);
            modelBuilder.Entity<Loai>().Property(l => l.Ten).IsUnicode(true);
            modelBuilder.Entity<Chap>().Property(c => c.TieuDe).IsUnicode(true);
            modelBuilder.Entity<Chap>().Property(c => c.NoiDung).IsUnicode(true);

            // Keys & Table Names
            modelBuilder.Entity<User>().ToTable("NguoiDung");
            modelBuilder.Entity<TacGia>().ToTable("TacGia");
            modelBuilder.Entity<Loai>().ToTable("TheLoai");
            modelBuilder.Entity<Truyen>().ToTable("Truyen");
            modelBuilder.Entity<Chap>().ToTable("Chuong");
            
            modelBuilder.Entity<TruyenLoai>()
                .ToTable("Truyen_TheLoai")
                .HasKey(t => new { t.TruyenId, t.LoaiId });

            modelBuilder.Entity<NhomDich>().ToTable("NhomDich");
            modelBuilder.Entity<Comment>().ToTable("BinhLuan");
            modelBuilder.Entity<Rating>().ToTable("DanhGia");
            modelBuilder.Entity<Wallet>().ToTable("ViTien").HasKey(w => w.UserId);
            modelBuilder.Entity<Transaction>().ToTable("GiaoDich");
            modelBuilder.Entity<PurchasedChapter>().ToTable("ChuongDaMua").HasKey(p => new { p.UserId, p.ChapId });
            modelBuilder.Entity<Notification>().ToTable("ThongBao");
            modelBuilder.Entity<Favorite>().ToTable("TheoDoi");
            modelBuilder.Entity<ReadingHistory>().ToTable("LichSuDoc");

            // Relationships & Constraints
            
            // FK: Truyen → NhomDich
            modelBuilder.Entity<Truyen>()
                .HasOne(t => t.NhomDich)
                .WithMany(n => n.Truyens)
                .HasForeignKey(t => t.NhomDichId)
                .OnDelete(DeleteBehavior.SetNull);

            // FK: Truyen → TacGia
            modelBuilder.Entity<Truyen>()
                .HasOne(t => t.TacGia)
                .WithMany(tg => tg.Truyens)
                .HasForeignKey(t => t.TacGiaId)
                .OnDelete(DeleteBehavior.SetNull);

            // --- LichSuDoc (Reading history) - Fix cascade paths ---
            modelBuilder.Entity<ReadingHistory>()
                .HasOne(rh => rh.User)
                .WithMany()
                .HasForeignKey(rh => rh.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ReadingHistory>()
                .HasOne(rh => rh.Chap)
                .WithMany()
                .HasForeignKey(rh => rh.ChapId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ReadingHistory>()
                .HasOne(rh => rh.Truyen)
                .WithMany()
                .HasForeignKey(rh => rh.TruyenId)
                .OnDelete(DeleteBehavior.NoAction); // Prevents multiple cascade paths from Truyen -> Chap -> History

            // --- BinhLuan (Comments) ---
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Truyen)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TruyenId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.ParentComment)
                .WithMany(c => c.Replies)
                .HasForeignKey(c => c.BinhLuanChaId)
                .OnDelete(DeleteBehavior.NoAction);

            // --- DanhGia (Ratings) ---
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Truyen)
                .WithMany(t => t.Ratings)
                .HasForeignKey(r => r.TruyenId)
                .OnDelete(DeleteBehavior.NoAction);

            // --- ViTien (Wallets) ---
            modelBuilder.Entity<Wallet>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- GiaoDich (Transactions) ---
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // --- ChuongDaMua (PurchasedChapters) ---
            modelBuilder.Entity<PurchasedChapter>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<PurchasedChapter>()
                .HasOne(p => p.Chap)
                .WithMany()
                .HasForeignKey(p => p.ChapId)
                .OnDelete(DeleteBehavior.NoAction);

            // --- ThongBao (Notifications) ---
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}