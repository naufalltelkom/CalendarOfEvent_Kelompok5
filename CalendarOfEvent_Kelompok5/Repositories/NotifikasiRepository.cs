using System;
using System.Collections.Generic;
using System.Linq;
using CalendarOfEvent_Kelompok5.Models;

namespace CalendarOfEvent_Kelompok5.Repositories
{
    public class NotifikasiRepository : BaseRepository<Notifikasi>
    {
        public NotifikasiRepository(AppDbContext db) : base(db) { }

        public List<Notifikasi> GetByKelas(string kelas)
        {
            return _db.Notifikasis
                .Where(n => n.TargetKelas == "Semua Kelas" || n.TargetKelas.ToLower() == kelas.ToLower())
                .OrderByDescending(n => n.TanggalDibuat)
                .ToList();
        }

        public void KirimNotifikasi(string targetKelas, string pesan, int? userId = null)
        {
            _db.Notifikasis.Add(new Notifikasi
            {
                TargetKelas = targetKelas,
                Pesan = pesan,
                TanggalDibuat = DateTime.Now,
                SudahDibaca = false,
                UserId = userId
            });
            _db.SaveChanges();
        }

        public void TandaiSemuaDibaca(string kelas)
        {
            var list = _db.Notifikasis
                .Where(n => !n.SudahDibaca &&
                            (n.TargetKelas == "Semua Kelas" || n.TargetKelas.ToLower() == kelas.ToLower()))
                .ToList();

            foreach (var n in list)
                n.SudahDibaca = true;

            _db.SaveChanges();
        }
    }
}
