# Calendar of Event & Lesson Timetable (CLI + SQLite)

Proyek Penilaian Sumatif Akhir Semester (PSAS) Ganjil 2026/2027 — Mata Pelajaran **Pemrograman Berbasis Teks, Grafis, dan Multimedia (MK2)** & **Basis Data (MK1)**.

## Identitas Kelompok
- **Kelas**: XI PPLG 4
- **Tema Besar**: School Management
- **Kelompok**: Kelompok 5 (Calendar of Event & Lesson Timetable)
- **Anggota**:
  1. Anabella Earlene Andiwa (03)
  2. Aufa Abdurrahman (06)
  3. Naufal Azka Ilhami (19)
  4. Naufal Mirza Nugraha (20)
  5. Rafasyah Javas Nararya (22)

## Fitur Utama & Use Case
1. **Login Multi-Role** (`Siswa`, `Admin Kurikulum`, `Admin Organisasi`, `Kepala Sekolah`)
2. **Lihat Jadwal Pelajaran Berbasis Kelas** (otomatis terfilter sesuai kelas siswa + menampilkan jadwal momentum)
3. **Lihat Kalender Akademik & Event Sekolah**
4. **Notifikasi Perubahan Jadwal & Event**
5. **Kelola Jadwal Reguler** (CRUD oleh Admin Kurikulum)
6. **Kelola Jadwal Momentum (Dinamis)** + **Validasi Perubahan Jadwal** (cek bentrok ruangan/kelas & kirim notifikasi otomatis)
7. **Kelola Master Data** (User/Siswa, Mata Pelajaran, Ruangan)
8. **Kelola Event Organisasi** (CRUD oleh Admin Organisasi + notifikasi otomatis)
9. **Pantau Dashboard & Kalender Gabungan** (Kepala Sekolah, memanfaatkan Polymorphism `AgendaBase`)

## Konsep OOP yang Diterapkan
- **Abstraction & Inheritance**: `AgendaBase` (abstract class) diturunkan oleh `Kegiatan`, `JadwalPelajaran`, dan `JadwalMomentum`. `BaseRepository<T>` diturunkan oleh `KegiatanRepository`, `JadwalRepository`, dan `NotifikasiRepository`.
- **Polymorphism**: Method `GetLabelTipe()` dan `GetRingkasan()` di-override oleh masing-masing class turunan `AgendaBase` dan dipanggil secara polimorfik pada `List<AgendaBase>`.
- **Encapsulation**: Validasi password terpusat pada `User.SetPassword()` dan `User.VerifikasiPassword()`, serta enkapsulasi koneksi SQLite pada `DatabaseHelper`.

## Struktur Database SQLite (`database/CalendarOfEvent.db`)
Terdapat 7 tabel berelasi (PK–FK):
- `Users`
- `MataPelajarans`
- `Ruangans`
- `JadwalPelajarans` (FK ke `MataPelajarans`, `Ruangans`)
- `JadwalMomentums` (FK ke `MataPelajarans`, `Ruangans`, `Users`)
- `Kegiatans` (FK ke `Users`)
- `Notifikasis` (FK ke `Users`)

## Cara Menjalankan
```bash
dotnet restore
dotnet build
dotnet run --project CalendarOfEvent_Kelompok5
```

### Akun Demo
- **Siswa**: `Aufa541251058@telkom.sch.id` / `1234`
- **Admin Kurikulum**: `kurikulum@telkom.sch.id` / `1234`
- **Admin Organisasi**: `osis@telkom.sch.id` / `1234`
- **Kepala Sekolah**: `kepsek@telkom.sch.id` / `1234`
