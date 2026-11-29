using System.Collections.Generic;
using System.Linq;

namespace CalendarOfEvent_Kelompok5.Repositories
{
    /// <summary>
    /// Base repository generik untuk operasi CRUD standar ke SQLite via EF Core.
    /// </summary>
    public abstract class BaseRepository<T> where T : class
    {
        protected readonly AppDbContext _db;

        protected BaseRepository(AppDbContext db)
        {
            _db = db;
        }

        public virtual List<T> GetAll() => _db.Set<T>().ToList();

        public virtual T? GetById(int id) => _db.Set<T>().Find(id);

        public virtual void Add(T entity)
        {
            _db.Set<T>().Add(entity);
            _db.SaveChanges();
        }

        public virtual void Update(T entity)
        {
            _db.Set<T>().Update(entity);
            _db.SaveChanges();
        }

        public virtual bool Delete(int id)
        {
            var entity = GetById(id);
            if (entity == null) return false;
            _db.Set<T>().Remove(entity);
            _db.SaveChanges();
            return true;
        }
    }
}
