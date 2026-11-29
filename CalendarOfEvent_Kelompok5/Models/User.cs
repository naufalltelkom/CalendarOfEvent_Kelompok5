using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CalendarOfEvent_Kelompok5.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string Kelas { get; set; } = "-";

        [Required]
        public string Role { get; set; } = "Siswa";

        // Navigation properties
        public ICollection<Kegiatan> Kegiatans { get; set; } = new List<Kegiatan>();
        public ICollection<JadwalMomentum> JadwalMomentums { get; set; } = new List<JadwalMomentum>();
        public ICollection<Notifikasi> Notifikasis { get; set; } = new List<Notifikasi>();

        // Encapsulation: validasi password terpusat di dalam class User
        public bool VerifikasiPassword(string inputPassword)
        {
            return !string.IsNullOrWhiteSpace(inputPassword) && Password == inputPassword;
        }

        public bool SetPassword(string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 4)
                return false;

            Password = newPassword;
            return true;
        }
    }
}
