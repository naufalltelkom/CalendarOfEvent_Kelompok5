using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarOfEvent_Kelompok5.Models
{
    public class Notifikasi
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TargetKelas { get; set; } = "Semua Kelas";

        [Required]
        public string Pesan { get; set; } = string.Empty;

        public DateTime TanggalDibuat { get; set; } = DateTime.Now;

        public bool SudahDibaca { get; set; } = false;

        // Foreign Key -> Users (opsional pengirim/penerima)
        public int? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
    }
}
