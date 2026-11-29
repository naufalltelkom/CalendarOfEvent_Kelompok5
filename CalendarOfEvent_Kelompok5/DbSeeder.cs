using System;
using System.Linq;
using CalendarOfEvent_Kelompok5.Models;

namespace CalendarOfEvent_Kelompok5
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (!db.Users.Any())
            {
                db.Users.AddRange(
                    new User
                    {
                        Nama = "Aufa Abdurrahman",
                        Email = "Aufa541251058@telkom.sch.id",
                        Password = "1234",
                        Kelas = "XI PPLG 4",
                        Role = "Siswa"
                    },
                    new User
                    {
                        Nama = "Admin Kurikulum",
                        Email = "kurikulum@telkom.sch.id",
                        Password = "1234",
                        Kelas = "-",
                        Role = "Admin Kurikulum"
                    },
                    new User
                    {
                        Nama = "Admin Organisasi",
                        Email = "osis@telkom.sch.id",
                        Password = "1234",
                        Kelas = "-",
                        Role = "Admin Organisasi"
                    },
                    new User
                    {
                        Nama = "Kepala Sekolah",
                        Email = "kepsek@telkom.sch.id",
                        Password = "1234",
                        Kelas = "-",
                        Role = "Kepala Sekolah"
                    }
                );
                db.SaveChanges();
            }

            if (!db.MataPelajarans.Any())
            {
                db.MataPelajarans.AddRange(
                    new MataPelajaran
                    {
                        NamaMapel = "Pemrograman Berbasis Teks (MK2)",
                        NamaGuru = "Budi Santoso, S.Kom",
                        Keterangan = "Mata pelajaran produktif PPLG"
                    },
                    new MataPelajaran
                    {
                        NamaMapel = "Basis Data (MK1)",
                        NamaGuru = "Rina Wijaya, S.T",
                        Keterangan = "Desain dan implementasi SQLite"
                    },
                    new MataPelajaran
                    {
                        NamaMapel = "Matematika",
                        NamaGuru = "Siti Aminah, S.Pd",
                        Keterangan = "Mata pelajaran umum"
                    }
                );
                db.SaveChanges();
            }

            if (!db.Ruangans.Any())
            {
                db.Ruangans.AddRange(
                    new Ruangan
                    {
                        KodeRuangan = "LAB-RPL1",
                        NamaRuangan = "Lab PPLG 1",
                        Kapasitas = 36,
                        Keterangan = "Laboratorium komputer lantai 2"
                    },
                    new Ruangan
                    {
                        KodeRuangan = "LAB-RPL2",
                        NamaRuangan = "Lab PPLG 2",
                        Kapasitas = 36,
                        Keterangan = "Laboratorium jaringan & database"
                    },
                    new Ruangan
                    {
                        KodeRuangan = "R-12",
                        NamaRuangan = "Ruang Teori 12",
                        Kapasitas = 40,
                        Keterangan = "Ruang kelas reguler"
                    }
                );
                db.SaveChanges();
            }

            if (!db.JadwalPelajarans.Any())
            {
                var mapel1 = db.MataPelajarans.First(m => m.NamaMapel.Contains("MK2"));
                var mapel2 = db.MataPelajarans.First(m => m.NamaMapel.Contains("MK1"));
                var mapel3 = db.MataPelajarans.First(m => m.NamaMapel == "Matematika");

                var lab1 = db.Ruangans.First(r => r.KodeRuangan == "LAB-RPL1");
                var lab2 = db.Ruangans.First(r => r.KodeRuangan == "LAB-RPL2");
                var r12 = db.Ruangans.First(r => r.KodeRuangan == "R-12");

                db.JadwalPelajarans.AddRange(
                    new JadwalPelajaran
                    {
                        Kelas = "XI PPLG 4",
                        Hari = "Senin",
                        MataPelajaranId = mapel1.Id,
                        RuanganId = lab1.Id,
                        JamMulai = new TimeSpan(7, 0, 0),
                        JamSelesai = new TimeSpan(9, 30, 0),
                        Status = "Aktif"
                    },
                    new JadwalPelajaran
                    {
                        Kelas = "XI PPLG 4",
                        Hari = "Selasa",
                        MataPelajaranId = mapel2.Id,
                        RuanganId = lab2.Id,
                        JamMulai = new TimeSpan(7, 0, 0),
                        JamSelesai = new TimeSpan(9, 30, 0),
                        Status = "Aktif"
                    },
                    new JadwalPelajaran
                    {
                        Kelas = "XI PPLG 4",
                        Hari = "Rabu",
                        MataPelajaranId = mapel3.Id,
                        RuanganId = r12.Id,
                        JamMulai = new TimeSpan(8, 30, 0),
                        JamSelesai = new TimeSpan(10, 0, 0),
                        Status = "Aktif"
                    },
                    new JadwalPelajaran
                    {
                        Kelas = "XI PPLG 1",
                        Hari = "Senin",
                        MataPelajaranId = mapel2.Id,
                        RuanganId = lab2.Id,
                        JamMulai = new TimeSpan(7, 0, 0),
                        JamSelesai = new TimeSpan(9, 30, 0),
                        Status = "Aktif"
                    }
                );
                db.SaveChanges();
            }

            if (!db.Kegiatans.Any())
            {
                var adminOrg = db.Users.FirstOrDefault(u => u.Role == "Admin Organisasi");

                db.Kegiatans.AddRange(
                    new Kegiatan
                    {
                        NamaKegiatan = "Upacara Bendera",
                        Deskripsi = "Upacara rutin setiap hari Senin",
                        Tanggal = new DateTime(2026, 12, 7),
                        Lokasi = "Lapangan Sekolah",
                        SasaranKelas = "Semua Kelas",
                        Kategori = "Rutin",
                        PenanggungJawabUserId = adminOrg?.Id
                    },
                    new Kegiatan
                    {
                        NamaKegiatan = "Class Meeting",
                        Deskripsi = "Pekan olahraga dan seni antar kelas",
                        Tanggal = new DateTime(2026, 12, 14),
                        Lokasi = "Aula Sekolah",
                        SasaranKelas = "X, XI, XII",
                        Kategori = "Organisasi",
                        PenanggungJawabUserId = adminOrg?.Id
                    },
                    new Kegiatan
                    {
                        NamaKegiatan = "Pentas Seni",
                        Deskripsi = "Penampilan seni akhir semester",
                        Tanggal = new DateTime(2026, 12, 18),
                        Lokasi = "Aula Sekolah",
                        SasaranKelas = "Semua Kelas",
                        Kategori = "Seni",
                        PenanggungJawabUserId = adminOrg?.Id
                    }
                );
                db.SaveChanges();
            }

            if (!db.JadwalMomentums.Any())
            {
                var adminKur = db.Users.FirstOrDefault(u => u.Role == "Admin Kurikulum");
                var mapel1 = db.MataPelajarans.First();
                var lab2 = db.Ruangans.First(r => r.KodeRuangan == "LAB-RPL2");

                db.JadwalMomentums.Add(new JadwalMomentum
                {
                    Tanggal = new DateTime(2026, 12, 1),
                    Kelas = "XI PPLG 4",
                    MataPelajaranId = mapel1.Id,
                    RuanganId = lab2.Id,
                    JamMulai = new TimeSpan(7, 0, 0),
                    JamSelesai = new TimeSpan(9, 30, 0),
                    Keterangan = "Pindah ruangan ke Lab PPLG 2 karena maintenance Lab 1",
                    DibuatOlehUserId = adminKur?.Id
                });
                db.SaveChanges();
            }

            if (!db.Notifikasis.Any())
            {
                db.Notifikasis.Add(new Notifikasi
                {
                    TargetKelas = "XI PPLG 4",
                    Pesan = "[Jadwal Momentum] Tanggal 01-12-2026: Pemrograman Berbasis Teks (MK2) dipindahkan ke Lab PPLG 2.",
                    TanggalDibuat = DateTime.Now,
                    SudahDibaca = false
                });
                db.SaveChanges();
            }
        }
    }
}
