using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CalendarOfEvent_Kelompok5.Models
{
    public class MataPelajaran
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NamaMapel { get; set; } = string.Empty;

        [Required]
        public string NamaGuru { get; set; } = string.Empty;

        public string Keterangan { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<JadwalPelajaran> JadwalPelajarans { get; set; } = new List<JadwalPelajaran>();
        public ICollection<JadwalMomentum> JadwalMomentums { get; set; } = new List<JadwalMomentum>();
    }
}
