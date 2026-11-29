using System;
using System.Collections.Generic;
using System.Linq;
using CalendarOfEvent_Kelompok5.Models;
using CalendarOfEvent_Kelompok5.Repositories;

namespace CalendarOfEvent_Kelompok5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DatabaseHelper.InitializeDatabase();

            using var db = new AppDbContext();
            var masterRepo = new MasterDataRepository(db);
            var jadwalRepo = new JadwalRepository(db);
            var kegiatanRepo = new KegiatanRepository(db);
            var notifRepo = new NotifikasiRepository(db);

            while (true)
            {
                var currentUser = TampilkanLogin(masterRepo);
                if (currentUser == null)
                {
                    Console.WriteLine("Terima kasih telah menggunakan Calendar of Event SMK Telkom Purwokerto!");
                    break;
                }

                bool tetapLogin = true;
                while (tetapLogin)
                {
                    tetapLogin = currentUser.Role switch
                    {
                        "Siswa" => MenuSiswa(currentUser, jadwalRepo, kegiatanRepo, notifRepo),
                        "Admin Kurikulum" => MenuAdminKurikulum(currentUser, masterRepo, jadwalRepo, kegiatanRepo, notifRepo),
                        "Admin Organisasi" => MenuAdminOrganisasi(currentUser, kegiatanRepo, notifRepo),
                        "Kepala Sekolah" => MenuKepalaSekolah(currentUser, masterRepo, jadwalRepo, kegiatanRepo),
                        _ => false
                    };
                }
            }
        }

        static void BersihkanLayar()
        {
            if (!Console.IsOutputRedirected)
            {
                try { Console.Clear(); } catch { }
            }
            else
            {
                Console.WriteLine();
            }
        }

        // ==========================================
        // UC-01: LOGIN
        // ==========================================
        static User? TampilkanLogin(MasterDataRepository masterRepo)
        {
            while (true)
            {
                BersihkanLayar();
                Console.WriteLine("====================================================");
                Console.WriteLine("     CALENDAR OF EVENT & LESSON TIMETABLE (CLI)     ");
                Console.WriteLine("               SMK TELKOM PURWOKERTO                ");
                Console.WriteLine("====================================================");
                Console.WriteLine("Akun Demo:");
                Console.WriteLine("  1) Siswa            : Aufa541251058@telkom.sch.id");
                Console.WriteLine("  2) Admin Kurikulum  : kurikulum@telkom.sch.id");
                Console.WriteLine("  3) Admin Organisasi : osis@telkom.sch.id");
                Console.WriteLine("  4) Kepala Sekolah   : kepsek@telkom.sch.id");
                Console.WriteLine("  Ketik 'exit' pada email untuk keluar aplikasi.");
                Console.WriteLine("----------------------------------------------------");

                Console.Write("Email    : ");
                string email = (Console.ReadLine() ?? "").Trim();
                if (email.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    return null;

                Console.Write("Password : ");
                string password = (Console.ReadLine() ?? "").Trim();

                var user = masterRepo.Login(email, password);
                if (user != null)
                {
                    Console.WriteLine($"\nLogin berhasil! Selamat datang, {user.Nama} ({user.Role}).");
                    Jeda();
                    return user;
                }

                Console.WriteLine("\n[GAGAL] Email atau password salah! Silakan coba lagi.");
                Jeda();
            }
        }

        // ==========================================
        // MENU SISWA (UC-02, UC-03, UC-04, UC-11)
        // ==========================================
        static bool MenuSiswa(
            User user,
            JadwalRepository jadwalRepo,
            KegiatanRepository kegiatanRepo,
            NotifikasiRepository notifRepo)
        {
            BersihkanLayar();
            int unreadCount = notifRepo.GetByKelas(user.Kelas).Count(n => !n.SudahDibaca);

            Console.WriteLine("====================================================");
            Console.WriteLine($" MENU SISWA | {user.Nama} ({user.Kelas})");
            Console.WriteLine("====================================================");
            Console.WriteLine("1. Lihat Jadwal Pelajaran Kelas Saya");
            Console.WriteLine("2. Lihat Kalender Akademik & Event Sekolah");
            Console.WriteLine($"3. Lihat Notifikasi Perubahan Jadwal ({unreadCount} baru)");
            Console.WriteLine("4. Logout / Ganti Akun");
            Console.WriteLine("0. Keluar Aplikasi");
            Console.WriteLine("====================================================");
            Console.Write("Pilih menu: ");

            string pilihan = (Console.ReadLine() ?? "").Trim();
            switch (pilihan)
            {
                case "1":
                    LihatJadwalSiswa(user.Kelas, jadwalRepo);
                    Jeda();
                    return true;
                case "2":
                    TampilkanKalenderKegiatan(kegiatanRepo, user.Kelas);
                    Jeda();
                    return true;
                case "3":
                    TampilkanNotifikasiSiswa(user.Kelas, notifRepo);
                    Jeda();
                    return true;
                case "4":
                    return false;
                case "0":
                    Environment.Exit(0);
                    return false;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    Jeda();
                    return true;
            }
        }

        // UC-02 + UC-11: Filter Jadwal Berbasis Kelas
        static void LihatJadwalSiswa(string kelas, JadwalRepository jadwalRepo)
        {
            Console.WriteLine($"\n=== JADWAL PELAJARAN KELAS {kelas} ===");
            var reguler = jadwalRepo.GetByKelas(kelas);
            if (reguler.Count == 0)
            {
                Console.WriteLine("Belum ada jadwal reguler untuk kelas Anda.");
            }
            else
            {
                foreach (var j in reguler)
                    Console.WriteLine($"- {j.GetRingkasan()}");
            }

            var momentum = jadwalRepo.GetMomentumByKelas(kelas);
            if (momentum.Count > 0)
            {
                Console.WriteLine($"\n=== JADWAL MOMENTUM / PERUBAHAN MENDADAK ({kelas}) ===");
                foreach (var m in momentum)
                    Console.WriteLine($"* {m.GetRingkasan()}");
            }
        }

        // UC-04: Notifikasi Siswa
        static void TampilkanNotifikasiSiswa(string kelas, NotifikasiRepository notifRepo)
        {
            Console.WriteLine($"\n=== NOTIFIKASI UNTUK {kelas} ===");
            var list = notifRepo.GetByKelas(kelas);
            if (list.Count == 0)
            {
                Console.WriteLine("Belum ada notifikasi.");
                return;
            }

            foreach (var n in list)
            {
                string status = n.SudahDibaca ? "[Dibaca]" : "[BARU]";
                Console.WriteLine($"{status} ({n.TanggalDibuat:dd-MM-yyyy HH:mm}) {n.Pesan}");
            }

            notifRepo.TandaiSemuaDibaca(kelas);
            Console.WriteLine("\nSemua notifikasi telah ditandai sebagai dibaca.");
        }

        // ==========================================
        // MENU ADMIN KURIKULUM (UC-05, UC-06, UC-07, UC-10)
        // ==========================================
        static bool MenuAdminKurikulum(
            User user,
            MasterDataRepository masterRepo,
            JadwalRepository jadwalRepo,
            KegiatanRepository kegiatanRepo,
            NotifikasiRepository notifRepo)
        {
            BersihkanLayar();
            Console.WriteLine("====================================================");
            Console.WriteLine($" MENU ADMIN KURIKULUM | {user.Nama}");
            Console.WriteLine("====================================================");
            Console.WriteLine("1. Kelola Jadwal Reguler (CRUD)");
            Console.WriteLine("2. Kelola Jadwal Momentum / Dinamis");
            Console.WriteLine("3. Kelola Master Data (User, Mapel, Ruangan)");
            Console.WriteLine("4. Lihat Kalender Akademik & Event Sekolah");
            Console.WriteLine("5. Logout / Ganti Akun");
            Console.WriteLine("0. Keluar Aplikasi");
            Console.WriteLine("====================================================");
            Console.Write("Pilih menu: ");

            string pilihan = (Console.ReadLine() ?? "").Trim();
            switch (pilihan)
            {
                case "1":
                    KelolaJadwalReguler(masterRepo, jadwalRepo);
                    Jeda();
                    return true;
                case "2":
                    KelolaJadwalMomentum(user, masterRepo, jadwalRepo, notifRepo);
                    Jeda();
                    return true;
                case "3":
                    KelolaMasterData(masterRepo);
                    Jeda();
                    return true;
                case "4":
                    TampilkanKalenderKegiatan(kegiatanRepo, null);
                    Jeda();
                    return true;
                case "5":
                    return false;
                case "0":
                    Environment.Exit(0);
                    return false;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    Jeda();
                    return true;
            }
        }

        // UC-05: Kelola Jadwal Reguler
        static void KelolaJadwalReguler(MasterDataRepository masterRepo, JadwalRepository jadwalRepo)
        {
            Console.WriteLine("\n=== KELOLA JADWAL REGULER ===");
            Console.WriteLine("1. Tampilkan Semua Jadwal Reguler");
            Console.WriteLine("2. Tambah Jadwal Reguler");
            Console.WriteLine("3. Ubah Status/Jam Jadwal Reguler");
            Console.WriteLine("4. Hapus Jadwal Reguler");
            Console.Write("Pilih: ");
            string sub = (Console.ReadLine() ?? "").Trim();

            if (sub == "1")
            {
                var all = jadwalRepo.GetAll();
                foreach (var j in all)
                    Console.WriteLine($"ID {j.Id}: {j.GetRingkasan()} [{j.Status}]");
            }
            else if (sub == "2")
            {
                Console.Write("Kelas (mis. XI PPLG 4): ");
                string kelas = (Console.ReadLine() ?? "").Trim();
                Console.Write("Hari (mis. Kamis): ");
                string hari = (Console.ReadLine() ?? "").Trim();

                Console.WriteLine("\nDaftar Mata Pelajaran:");
                foreach (var mp in masterRepo.GetAllMapel())
                    Console.WriteLine($"  {mp.Id}. {mp.NamaMapel} ({mp.NamaGuru})");
                Console.Write("Pilih ID Mapel: ");
                if (!int.TryParse(Console.ReadLine(), out int mapelId) || masterRepo.GetMapelById(mapelId) == null)
                {
                    Console.WriteLine("ID Mapel tidak valid!");
                    return;
                }

                Console.WriteLine("\nDaftar Ruangan:");
                foreach (var r in masterRepo.GetAllRuangan())
                    Console.WriteLine($"  {r.Id}. {r.KodeRuangan} - {r.NamaRuangan}");
                Console.Write("Pilih ID Ruangan: ");
                if (!int.TryParse(Console.ReadLine(), out int ruangId) || masterRepo.GetRuanganById(ruangId) == null)
                {
                    Console.WriteLine("ID Ruangan tidak valid!");
                    return;
                }

                Console.Write("Jam Mulai (HH:mm): ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan jamMulai))
                {
                    Console.WriteLine("Format jam tidak valid!");
                    return;
                }
                Console.Write("Jam Selesai (HH:mm): ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan jamSelesai) || jamSelesai <= jamMulai)
                {
                    Console.WriteLine("Jam selesai tidak valid!");
                    return;
                }

                jadwalRepo.Add(new JadwalPelajaran
                {
                    Kelas = kelas,
                    Hari = hari,
                    MataPelajaranId = mapelId,
                    RuanganId = ruangId,
                    JamMulai = jamMulai,
                    JamSelesai = jamSelesai,
                    Status = "Aktif"
                });
                Console.WriteLine("Jadwal reguler berhasil ditambahkan!");
            }
            else if (sub == "3")
            {
                foreach (var j in jadwalRepo.GetAll())
                    Console.WriteLine($"ID {j.Id}: {j.GetRingkasan()} [{j.Status}]");

                Console.Write("Masukkan ID Jadwal yang diubah: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("ID tidak valid!");
                    return;
                }
                var jadwal = jadwalRepo.GetById(id);
                if (jadwal == null)
                {
                    Console.WriteLine("Jadwal tidak ditemukan!");
                    return;
                }
                Console.Write("Status baru (Aktif/Nonaktif): ");
                string status = (Console.ReadLine() ?? "").Trim();
                if (!string.IsNullOrEmpty(status)) jadwal.Status = status;

                jadwalRepo.Update(jadwal);
                Console.WriteLine("Jadwal reguler berhasil diperbarui!");
            }
            else if (sub == "4")
            {
                foreach (var j in jadwalRepo.GetAll())
                    Console.WriteLine($"ID {j.Id}: {j.GetRingkasan()}");
                Console.Write("Masukkan ID Jadwal yang dihapus: ");
                if (int.TryParse(Console.ReadLine(), out int id) && jadwalRepo.Delete(id))
                    Console.WriteLine("Jadwal reguler berhasil dihapus!");
                else
                    Console.WriteLine("Data tidak ditemukan atau ID tidak valid.");
            }
        }

        // UC-06 + UC-10: Kelola Jadwal Momentum + Validasi Perubahan Jadwal + Notifikasi
        static void KelolaJadwalMomentum(
            User admin,
            MasterDataRepository masterRepo,
            JadwalRepository jadwalRepo,
            NotifikasiRepository notifRepo)
        {
            Console.WriteLine("\n=== KELOLA JADWAL MOMENTUM (DINAMIS) ===");
            Console.WriteLine("1. Lihat Semua Jadwal Momentum");
            Console.WriteLine("2. Tambah Jadwal Momentum (Override)");
            Console.WriteLine("3. Hapus Jadwal Momentum");
            Console.Write("Pilih: ");
            string sub = (Console.ReadLine() ?? "").Trim();

            if (sub == "1")
            {
                var list = jadwalRepo.GetAllMomentum();
                if (list.Count == 0) Console.WriteLine("Belum ada jadwal momentum.");
                foreach (var m in list)
                    Console.WriteLine($"ID {m.Id}: {m.GetRingkasan()}");
            }
            else if (sub == "2")
            {
                Console.Write("Tanggal perubahan (yyyy-MM-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime tanggal))
                {
                    Console.WriteLine("Format tanggal tidak valid!");
                    return;
                }
                Console.Write("Kelas sasaran (mis. XI PPLG 4): ");
                string kelas = (Console.ReadLine() ?? "").Trim();
                if (string.IsNullOrEmpty(kelas))
                {
                    Console.WriteLine("Kelas wajib diisi!");
                    return;
                }

                Console.WriteLine("\nDaftar Mata Pelajaran:");
                foreach (var mp in masterRepo.GetAllMapel())
                    Console.WriteLine($"  {mp.Id}. {mp.NamaMapel}");
                Console.Write("Pilih ID Mapel: ");
                if (!int.TryParse(Console.ReadLine(), out int mapelId))
                {
                    Console.WriteLine("ID Mapel tidak valid!");
                    return;
                }
                var mapel = masterRepo.GetMapelById(mapelId);
                if (mapel == null)
                {
                    Console.WriteLine("Mapel tidak ditemukan!");
                    return;
                }

                Console.WriteLine("\nDaftar Ruangan:");
                foreach (var r in masterRepo.GetAllRuangan())
                    Console.WriteLine($"  {r.Id}. {r.KodeRuangan} - {r.NamaRuangan}");
                Console.Write("Pilih ID Ruangan: ");
                if (!int.TryParse(Console.ReadLine(), out int ruangId))
                {
                    Console.WriteLine("ID Ruangan tidak valid!");
                    return;
                }
                var ruang = masterRepo.GetRuanganById(ruangId);
                if (ruang == null)
                {
                    Console.WriteLine("Ruangan tidak ditemukan!");
                    return;
                }

                Console.Write("Jam Mulai (HH:mm): ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan jamMulai))
                {
                    Console.WriteLine("Format jam tidak valid!");
                    return;
                }
                Console.Write("Jam Selesai (HH:mm): ");
                if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan jamSelesai))
                {
                    Console.WriteLine("Format jam tidak valid!");
                    return;
                }

                // UC-10: Validasi Perubahan Jadwal
                var (valid, pesan) = jadwalRepo.ValidasiPerubahanJadwal(tanggal, kelas, ruangId, jamMulai, jamSelesai);
                if (!valid)
                {
                    Console.WriteLine($"\n[DITOLAK] {pesan}");
                    return;
                }

                Console.Write("Keterangan perubahan: ");
                string ket = (Console.ReadLine() ?? "").Trim();

                jadwalRepo.AddMomentum(new JadwalMomentum
                {
                    Tanggal = tanggal,
                    Kelas = kelas,
                    MataPelajaranId = mapelId,
                    RuanganId = ruangId,
                    JamMulai = jamMulai,
                    JamSelesai = jamSelesai,
                    Keterangan = ket,
                    DibuatOlehUserId = admin.Id
                });

                notifRepo.KirimNotifikasi(
                    kelas,
                    $"[Jadwal Momentum] {tanggal:dd-MM-yyyy} ({jamMulai:hh\\:mm}-{jamSelesai:hh\\:mm}): {mapel.NamaMapel} di {ruang.NamaRuangan}. Ket: {ket}",
                    admin.Id);

                Console.WriteLine("\n[SUKSES] Jadwal momentum tersimpan & notifikasi dikirim ke siswa!");
            }
            else if (sub == "3")
            {
                foreach (var m in jadwalRepo.GetAllMomentum())
                    Console.WriteLine($"ID {m.Id}: {m.GetRingkasan()}");
                Console.Write("Masukkan ID Jadwal Momentum yang dihapus: ");
                if (int.TryParse(Console.ReadLine(), out int id) && jadwalRepo.DeleteMomentum(id))
                    Console.WriteLine("Jadwal momentum berhasil dihapus!");
                else
                    Console.WriteLine("Data tidak ditemukan atau ID tidak valid.");
            }
        }

        // UC-07: Kelola Master Data
        static void KelolaMasterData(MasterDataRepository masterRepo)
        {
            Console.WriteLine("\n=== KELOLA MASTER DATA ===");
            Console.WriteLine("1. Lihat & Tambah Akun User/Siswa");
            Console.WriteLine("2. Lihat & Tambah Mata Pelajaran");
            Console.WriteLine("3. Lihat & Tambah Ruangan");
            Console.Write("Pilih: ");
            string sub = (Console.ReadLine() ?? "").Trim();

            if (sub == "1")
            {
                foreach (var u in masterRepo.GetAllUsers())
                    Console.WriteLine($"ID {u.Id}: {u.Nama} | {u.Email} | Role: {u.Role} | Kelas: {u.Kelas}");

                Console.Write("\nTambah user baru? (y/n): ");
                if ((Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Nama: ");
                    string nama = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Email: ");
                    string email = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Password (min 4 karakter): ");
                    string pw = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Role (Siswa/Admin Kurikulum/Admin Organisasi/Kepala Sekolah): ");
                    string role = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Kelas (isi '-' jika bukan siswa): ");
                    string kelas = (Console.ReadLine() ?? "-").Trim();

                    var newUser = new User { Nama = nama, Email = email, Role = role, Kelas = kelas };
                    if (!newUser.SetPassword(pw))
                    {
                        Console.WriteLine("Password minimal 4 karakter!");
                        return;
                    }
                    masterRepo.AddUser(newUser);
                    Console.WriteLine("User berhasil ditambahkan!");
                }
            }
            else if (sub == "2")
            {
                foreach (var m in masterRepo.GetAllMapel())
                    Console.WriteLine($"ID {m.Id}: {m.NamaMapel} - {m.NamaGuru}");

                Console.Write("\nTambah mata pelajaran baru? (y/n): ");
                if ((Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Nama Mapel: ");
                    string nama = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Nama Guru: ");
                    string guru = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Keterangan: ");
                    string ket = (Console.ReadLine() ?? "").Trim();

                    masterRepo.AddMapel(new MataPelajaran { NamaMapel = nama, NamaGuru = guru, Keterangan = ket });
                    Console.WriteLine("Mata pelajaran berhasil ditambahkan!");
                }
            }
            else if (sub == "3")
            {
                foreach (var r in masterRepo.GetAllRuangan())
                    Console.WriteLine($"ID {r.Id}: [{r.KodeRuangan}] {r.NamaRuangan} (Kapasitas: {r.Kapasitas})");

                Console.Write("\nTambah ruangan baru? (y/n): ");
                if ((Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Kode Ruangan: ");
                    string kode = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Nama Ruangan: ");
                    string nama = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Kapasitas: ");
                    int.TryParse(Console.ReadLine(), out int kap);

                    masterRepo.AddRuangan(new Ruangan { KodeRuangan = kode, NamaRuangan = nama, Kapasitas = kap > 0 ? kap : 36 });
                    Console.WriteLine("Ruangan berhasil ditambahkan!");
                }
            }
        }

        // ==========================================
        // MENU ADMIN ORGANISASI (UC-08, UC-03)
        // ==========================================
        static bool MenuAdminOrganisasi(
            User user,
            KegiatanRepository kegiatanRepo,
            NotifikasiRepository notifRepo)
        {
            BersihkanLayar();
            Console.WriteLine("====================================================");
            Console.WriteLine($" MENU ADMIN ORGANISASI | {user.Nama}");
            Console.WriteLine("====================================================");
            Console.WriteLine("1. Tambah Event / Kegiatan Organisasi");
            Console.WriteLine("2. Tampilkan Daftar Event / Kalender Akademik");
            Console.WriteLine("3. Ubah Event / Kegiatan");
            Console.WriteLine("4. Hapus Event / Kegiatan");
            Console.WriteLine("5. Logout / Ganti Akun");
            Console.WriteLine("0. Keluar Aplikasi");
            Console.WriteLine("====================================================");
            Console.Write("Pilih menu: ");

            string pilihan = (Console.ReadLine() ?? "").Trim();
            switch (pilihan)
            {
                case "1":
                    TambahKegiatan(user, kegiatanRepo, notifRepo);
                    Jeda();
                    return true;
                case "2":
                    TampilkanKalenderKegiatan(kegiatanRepo, null);
                    Jeda();
                    return true;
                case "3":
                    UbahKegiatan(kegiatanRepo);
                    Jeda();
                    return true;
                case "4":
                    HapusKegiatan(kegiatanRepo);
                    Jeda();
                    return true;
                case "5":
                    return false;
                case "0":
                    Environment.Exit(0);
                    return false;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    Jeda();
                    return true;
            }
        }

        static void TambahKegiatan(User admin, KegiatanRepository kegiatanRepo, NotifikasiRepository notifRepo)
        {
            Console.WriteLine("\n=== TAMBAH EVENT / KEGIATAN ===");
            Console.Write("Nama kegiatan: ");
            string nama = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrEmpty(nama))
            {
                Console.WriteLine("Nama kegiatan wajib diisi!");
                return;
            }

            Console.Write("Deskripsi: ");
            string deskripsi = (Console.ReadLine() ?? "").Trim();

            Console.Write("Tanggal (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime tanggal))
            {
                Console.WriteLine("Format tanggal tidak valid!");
                return;
            }

            Console.Write("Lokasi: ");
            string lokasi = (Console.ReadLine() ?? "").Trim();

            Console.Write("Sasaran kelas (mis. Semua Kelas / XI PPLG 4): ");
            string kelas = (Console.ReadLine() ?? "Semua Kelas").Trim();
            if (string.IsNullOrEmpty(kelas)) kelas = "Semua Kelas";

            Console.Write("Kategori (Rutin/Organisasi/Seni/Akademik): ");
            string kategori = (Console.ReadLine() ?? "Organisasi").Trim();

            var kegiatan = new Kegiatan
            {
                NamaKegiatan = nama,
                Deskripsi = deskripsi,
                Tanggal = tanggal,
                Lokasi = lokasi,
                SasaranKelas = kelas,
                Kategori = kategori,
                PenanggungJawabUserId = admin.Id
            };

            kegiatanRepo.Add(kegiatan);
            notifRepo.KirimNotifikasi(kelas, $"[Event Baru] {nama} pada {tanggal:dd-MM-yyyy} di {lokasi}.", admin.Id);
            Console.WriteLine("Kegiatan berhasil ditambahkan & notifikasi dikirim!");
        }

        static void TampilkanKalenderKegiatan(KegiatanRepository kegiatanRepo, string? filterKelas)
        {
            Console.WriteLine("\n=== KALENDER AKADEMIK & EVENT SEKOLAH ===");
            var daftar = string.IsNullOrEmpty(filterKelas)
                ? kegiatanRepo.GetAll()
                : kegiatanRepo.GetByKelas(filterKelas);

            if (daftar.Count == 0)
            {
                Console.WriteLine("Belum ada data kegiatan.");
                return;
            }

            foreach (var k in daftar)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"ID       : {k.Id} ({k.GetLabelTipe()})");
                Console.WriteLine($"Ringkas  : {k.GetRingkasan()}");
                Console.WriteLine($"Deskripsi: {k.Deskripsi}");
            }
            Console.WriteLine("--------------------------------------------------");
        }

        static void UbahKegiatan(KegiatanRepository kegiatanRepo)
        {
            Console.WriteLine("\n=== UBAH KEGIATAN ===");
            TampilkanKalenderKegiatan(kegiatanRepo, null);

            Console.Write("\nMasukkan ID kegiatan: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID tidak valid!");
                return;
            }

            var kegiatan = kegiatanRepo.GetById(id);
            if (kegiatan == null)
            {
                Console.WriteLine("Data tidak ditemukan!");
                return;
            }

            Console.Write($"Nama baru ({kegiatan.NamaKegiatan}): ");
            string nama = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrEmpty(nama)) kegiatan.NamaKegiatan = nama;

            Console.Write($"Lokasi baru ({kegiatan.Lokasi}): ");
            string lokasi = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrEmpty(lokasi)) kegiatan.Lokasi = lokasi;

            Console.Write($"Kategori baru ({kegiatan.Kategori}): ");
            string kategori = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrEmpty(kategori)) kegiatan.Kategori = kategori;

            kegiatanRepo.Update(kegiatan);
            Console.WriteLine("Kegiatan berhasil diperbarui!");
        }

        static void HapusKegiatan(KegiatanRepository kegiatanRepo)
        {
            Console.WriteLine("\n=== HAPUS KEGIATAN ===");
            TampilkanKalenderKegiatan(kegiatanRepo, null);

            Console.Write("\nMasukkan ID kegiatan: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID tidak valid!");
                return;
            }

            var kegiatan = kegiatanRepo.GetById(id);
            if (kegiatan == null)
            {
                Console.WriteLine("Data tidak ditemukan!");
                return;
            }

            Console.Write($"Yakin ingin menghapus '{kegiatan.NamaKegiatan}'? (y/n): ");
            string konfirmasi = (Console.ReadLine() ?? "").Trim();
            if (konfirmasi.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                kegiatanRepo.Delete(id);
                Console.WriteLine("Kegiatan berhasil dihapus!");
            }
            else
            {
                Console.WriteLine("Penghapusan dibatalkan.");
            }
        }

        // ==========================================
        // MENU KEPALA SEKOLAH (UC-09, UC-03)
        // ==========================================
        static bool MenuKepalaSekolah(
            User user,
            MasterDataRepository masterRepo,
            JadwalRepository jadwalRepo,
            KegiatanRepository kegiatanRepo)
        {
            BersihkanLayar();
            Console.WriteLine("====================================================");
            Console.WriteLine($" MENU KEPALA SEKOLAH | {user.Nama}");
            Console.WriteLine("====================================================");
            Console.WriteLine("1. Pantau Ringkasan & Kalender Gabungan (Polymorphism)");
            Console.WriteLine("2. Pantau Seluruh Jadwal Reguler");
            Console.WriteLine("3. Pantau Seluruh Jadwal Momentum");
            Console.WriteLine("4. Pantau Kalender Event Sekolah");
            Console.WriteLine("5. Logout / Ganti Akun");
            Console.WriteLine("0. Keluar Aplikasi");
            Console.WriteLine("====================================================");
            Console.Write("Pilih menu: ");

            string pilihan = (Console.ReadLine() ?? "").Trim();
            switch (pilihan)
            {
                case "1":
                    PantauDashboardKepsek(masterRepo, jadwalRepo, kegiatanRepo);
                    Jeda();
                    return true;
                case "2":
                    Console.WriteLine("\n=== SELURUH JADWAL REGULER ===");
                    foreach (var j in jadwalRepo.GetAll())
                        Console.WriteLine($"- {j.GetRingkasan()}");
                    Jeda();
                    return true;
                case "3":
                    Console.WriteLine("\n=== SELURUH JADWAL MOMENTUM ===");
                    foreach (var m in jadwalRepo.GetAllMomentum())
                        Console.WriteLine($"- {m.GetRingkasan()}");
                    Jeda();
                    return true;
                case "4":
                    TampilkanKalenderKegiatan(kegiatanRepo, null);
                    Jeda();
                    return true;
                case "5":
                    return false;
                case "0":
                    Environment.Exit(0);
                    return false;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    Jeda();
                    return true;
            }
        }

        static void PantauDashboardKepsek(
            MasterDataRepository masterRepo,
            JadwalRepository jadwalRepo,
            KegiatanRepository kegiatanRepo)
        {
            Console.WriteLine("\n=== RINGKASAN SISTEM KALENDER & JADWAL ===");
            Console.WriteLine($"Total Pengguna     : {masterRepo.GetAllUsers().Count}");
            Console.WriteLine($"Total Mata Pelajaran: {masterRepo.GetAllMapel().Count}");
            Console.WriteLine($"Total Ruangan      : {masterRepo.GetAllRuangan().Count}");
            Console.WriteLine($"Total Jadwal Reguler: {jadwalRepo.GetAll().Count}");
            Console.WriteLine($"Total Jadwal Momentum: {jadwalRepo.GetAllMomentum().Count}");
            Console.WriteLine($"Total Event/Kegiatan: {kegiatanRepo.GetAll().Count}");

            // Polymorphism: menggabungkan Kegiatan, JadwalPelajaran, JadwalMomentum ke List<AgendaBase>
            var semuaAgenda = new List<AgendaBase>();
            semuaAgenda.AddRange(kegiatanRepo.GetAll());
            semuaAgenda.AddRange(jadwalRepo.GetAllMomentum());
            semuaAgenda.AddRange(jadwalRepo.GetAll());

            Console.WriteLine("\n=== SEMUA AGENDA (POLYMORPHISM: AgendaBase) ===");
            foreach (var item in semuaAgenda)
                Console.WriteLine($"[{item.GetLabelTipe()}] {item.GetRingkasan()}");
        }

        static void Jeda()
        {
            Console.WriteLine("\nTekan Enter untuk melanjutkan...");
            Console.ReadLine();
        }
    }
}
