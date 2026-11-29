using System.Collections.Generic;
using System.Linq;
using CalendarOfEvent_Kelompok5.Models;

namespace CalendarOfEvent_Kelompok5.Repositories
{
    public class MasterDataRepository
    {
        private readonly AppDbContext _db;

        public MasterDataRepository(AppDbContext db)
        {
            _db = db;
        }

        // --- USER / AUTH ---
        public User? Login(string email, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());
            if (user != null && user.VerifikasiPassword(password))
                return user;
            return null;
        }

        public List<User> GetAllUsers() => _db.Users.OrderBy(u => u.Role).ThenBy(u => u.Nama).ToList();

        public void AddUser(User user)
        {
            _db.Users.Add(user);
            _db.SaveChanges();
        }

        public bool DeleteUser(int id)
        {
            var u = _db.Users.Find(id);
            if (u == null) return false;
            _db.Users.Remove(u);
            _db.SaveChanges();
            return true;
        }

        // --- MATA PELAJARAN ---
        public List<MataPelajaran> GetAllMapel() => _db.MataPelajarans.OrderBy(m => m.NamaMapel).ToList();
        public MataPelajaran? GetMapelById(int id) => _db.MataPelajarans.Find(id);

        public void AddMapel(MataPelajaran mapel)
        {
            _db.MataPelajarans.Add(mapel);
            _db.SaveChanges();
        }

        // --- RUANGAN ---
        public List<Ruangan> GetAllRuangan() => _db.Ruangans.OrderBy(r => r.KodeRuangan).ToList();
        public Ruangan? GetRuanganById(int id) => _db.Ruangans.Find(id);

        public void AddRuangan(Ruangan ruangan)
        {
            _db.Ruangans.Add(ruangan);
            _db.SaveChanges();
        }
    }
}
