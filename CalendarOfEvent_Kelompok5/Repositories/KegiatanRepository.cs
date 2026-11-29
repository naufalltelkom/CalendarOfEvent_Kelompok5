using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using CalendarOfEvent_Kelompok5.Models;

namespace CalendarOfEvent_Kelompok5.Repositories
{
    public class KegiatanRepository : BaseRepository<Kegiatan>
    {
        public KegiatanRepository(AppDbContext db) : base(db) { }

        public override List<Kegiatan> GetAll()
        {
            return _db.Kegiatans
                .Include(k => k.PenanggungJawab)
                .OrderBy(k => k.Tanggal)
                .ToList();
        }

        public List<Kegiatan> GetByKelas(string kelas)
        {
            return _db.Kegiatans
                .Where(k => k.SasaranKelas == "Semua Kelas" || k.SasaranKelas.Contains(kelas))
                .OrderBy(k => k.Tanggal)
                .ToList();
        }
    }
}
