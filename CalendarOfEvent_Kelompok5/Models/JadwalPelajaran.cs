using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarOfEvent_Kelompok5.Models
{
    public class JadwalPelajaran : AgendaBase
    {
        [Required]
        public string Kelas { get; set; } = string.Empty;

        [Required]
        public string Hari { get; set; } = string.Empty;

        public TimeSpan JamMulai { get; set; }

        public TimeSpan JamSelesai { get; set; }

        public string Status { get; set; } = "Aktif";

        // Foreign Key -> MataPelajarans
        public int MataPelajaranId { get; set; }

        [ForeignKey(nameof(MataPelajaranId))]
        public MataPelajaran? MataPelajaran { get; set; }

        // Foreign Key -> Ruangans
        public int RuanganId { get; set; }

        [ForeignKey(nameof(RuanganId))]
        public Ruangan? Ruangan { get; set; }

        public override string GetLabelTipe() => "Jadwal Reguler";

        public override string GetRingkasan()
        {
            string mapel = MataPelajaran?.NamaMapel ?? "-";
            string guru = MataPelajaran?.NamaGuru ?? "-";
            string ruang = Ruangan?.NamaRuangan ?? "-";
            return $"[{Hari} {JamMulai:hh\\:mm}-{JamSelesai:hh\\:mm}] {Kelas} | {mapel} ({guru}) | Ruang: {ruang}";
        }
    }
}
