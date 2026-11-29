using Microsoft.EntityFrameworkCore;
using CalendarOfEvent_Kelompok5.Models;

namespace CalendarOfEvent_Kelompok5
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<MataPelajaran> MataPelajarans { get; set; }
        public DbSet<Ruangan> Ruangans { get; set; }
        public DbSet<JadwalPelajaran> JadwalPelajarans { get; set; }
        public DbSet<JadwalMomentum> JadwalMomentums { get; set; }
        public DbSet<Kegiatan> Kegiatans { get; set; }
        public DbSet<Notifikasi> Notifikasis { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={DatabaseHelper.GetDatabasePath()}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<JadwalPelajaran>()
                .HasOne(j => j.MataPelajaran)
                .WithMany(m => m.JadwalPelajarans)
                .HasForeignKey(j => j.MataPelajaranId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<JadwalPelajaran>()
                .HasOne(j => j.Ruangan)
                .WithMany(r => r.JadwalPelajarans)
                .HasForeignKey(j => j.RuanganId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<JadwalMomentum>()
                .HasOne(m => m.MataPelajaran)
                .WithMany(mp => mp.JadwalMomentums)
                .HasForeignKey(m => m.MataPelajaranId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<JadwalMomentum>()
                .HasOne(m => m.Ruangan)
                .WithMany(r => r.JadwalMomentums)
                .HasForeignKey(m => m.RuanganId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
