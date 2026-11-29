using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using CalendarOfEvent_Kelompok5.Models;

namespace CalendarOfEvent_Kelompok5.Repositories
{
    public class JadwalRepository : BaseRepository<JadwalPelajaran>
    {
        public JadwalRepository(AppDbContext db) : base(db) { }

        public override List<JadwalPelajaran> GetAll()
        {
            return _db.JadwalPelajarans
                .Include(j => j.MataPelajaran)
                .Include(j => j.Ruangan)
                .ToList()
                .OrderBy(j => j.Kelas)
                .ThenBy(j => j.Hari)
                .ThenBy(j => j.JamMulai)
                .ToList();
        }

        /// <summary>
        /// Use Case: Filter Jadwal Berbasis Kelas.
        /// </summary>
        public List<JadwalPelajaran> GetByKelas(string kelas)
        {
            return _db.JadwalPelajarans
                .Include(j => j.MataPelajaran)
                .Include(j => j.Ruangan)
                .Where(j => j.Kelas.ToLower() == kelas.ToLower())
                .ToList()
                .OrderBy(j => j.Hari)
                .ThenBy(j => j.JamMulai)
                .ToList();
        }

        public List<JadwalMomentum> GetAllMomentum()
        {
            return _db.JadwalMomentums
                .Include(m => m.MataPelajaran)
                .Include(m => m.Ruangan)
                .Include(m => m.DibuatOleh)
                .ToList()
                .OrderBy(m => m.Tanggal)
                .ThenBy(m => m.JamMulai)
                .ToList();
        }

        public List<JadwalMomentum> GetMomentumByKelas(string kelas)
        {
            return _db.JadwalMomentums
                .Include(m => m.MataPelajaran)
                .Include(m => m.Ruangan)
                .Where(m => m.Kelas.ToLower() == kelas.ToLower())
                .ToList()
                .OrderBy(m => m.Tanggal)
                .ThenBy(m => m.JamMulai)
                .ToList();
        }

        /// <summary>
        /// Use Case: Validasi Perubahan Jadwal (cek jam valid, bentrok ruangan, atau bentrok kelas).
        /// </summary>
        public (bool Valid, string Pesan) ValidasiPerubahanJadwal(
            DateTime tanggal, string kelas, int ruanganId, TimeSpan jamMulai, TimeSpan jamSelesai)
        {
            if (jamSelesai <= jamMulai)
                return (false, "Jam selesai harus lebih besar dari jam mulai!");

            var padaTanggal = _db.JadwalMomentums
                .Where(m => m.Tanggal.Date == tanggal.Date)
                .ToList();

            bool bentrokRuangan = padaTanggal.Any(m =>
                m.RuanganId == ruanganId &&
                jamMulai < m.JamSelesai &&
                jamSelesai > m.JamMulai);

            if (bentrokRuangan)
                return (false, "Ruangan sudah digunakan jadwal momentum lain pada jam tersebut!");

            bool bentrokKelas = padaTanggal.Any(m =>
                m.Kelas.ToLower() == kelas.ToLower() &&
                jamMulai < m.JamSelesai &&
                jamSelesai > m.JamMulai);

            if (bentrokKelas)
                return (false, $"Kelas {kelas} sudah memiliki jadwal momentum lain pada jam tersebut!");

            return (true, "Valid");
        }

        public void AddMomentum(JadwalMomentum momentum)
        {
            _db.JadwalMomentums.Add(momentum);
            _db.SaveChanges();
        }

        public bool DeleteMomentum(int id)
        {
            var m = _db.JadwalMomentums.Find(id);
            if (m == null) return false;
            _db.JadwalMomentums.Remove(m);
            _db.SaveChanges();
            return true;
        }
    }
}
