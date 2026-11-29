using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarOfEvent_Kelompok5.Models
{
    public class JadwalMomentum : AgendaBase
    {
        public DateTime Tanggal { get; set; }

        [Required]
        public string Kelas { get; set; } = string.Empty;

        public TimeSpan JamMulai { get; set; }

        public TimeSpan JamSelesai { get; set; }

        public string Keterangan { get; set; } = string.Empty;

        // Foreign Key -> MataPelajarans
        public int MataPelajaranId { get; set; }

        [ForeignKey(nameof(MataPelajaranId))]
        public MataPelajaran? MataPelajaran { get; set; }

        // Foreign Key -> Ruangans
        public int RuanganId { get; set; }

        [ForeignKey(nameof(RuanganId))]
        public Ruangan? Ruangan { get; set; }

        // Foreign Key -> Users
        public int? DibuatOlehUserId { get; set; }

        [ForeignKey(nameof(DibuatOlehUserId))]
        public User? DibuatOleh { get; set; }

        public override string GetLabelTipe() => "Jadwal Momentum (Dinamis)";

        public override string GetRingkasan()
        {
            string mapel = MataPelajaran?.NamaMapel ?? "-";
            string ruang = Ruangan?.NamaRuangan ?? "-";
            return $"[{Tanggal:dd-MM-yyyy} {JamMulai:hh\\:mm}-{JamSelesai:hh\\:mm}] {Kelas} | {mapel} | Ruang: {ruang} | Ket: {Keterangan}";
        }
    }
}
