using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarOfEvent_Kelompok5.Models
{
    public class Kegiatan : AgendaBase
    {
        [Required]
        public string NamaKegiatan { get; set; } = string.Empty;

        public string Deskripsi { get; set; } = string.Empty;

        public DateTime Tanggal { get; set; }

        public string Lokasi { get; set; } = string.Empty;

        public string SasaranKelas { get; set; } = "Semua Kelas";

        public string Kategori { get; set; } = "Umum";

        // Foreign Key -> Users
        public int? PenanggungJawabUserId { get; set; }

        [ForeignKey(nameof(PenanggungJawabUserId))]
        public User? PenanggungJawab { get; set; }

        public override string GetLabelTipe() => $"Event Sekolah ({Kategori})";

        public override string GetRingkasan()
        {
            return $"[{Tanggal:dd-MM-yyyy}] {NamaKegiatan} | Lokasi: {Lokasi} | Sasaran: {SasaranKelas}";
        }
    }
}
