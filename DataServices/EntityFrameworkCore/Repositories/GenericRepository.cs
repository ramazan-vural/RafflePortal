using RafflePortal.DataServices.EntityFrameworkCore.Context;

namespace RafflePortal.DataServices.EntityFrameworkCore.Repositories
{
    public class GenericRepository<TEntity> where TEntity : class, new()
    {
        private readonly RafflePortaldbContext _context;
        public GenericRepository(RafflePortaldbContext context)
        { 
        _context = context;
        }

        public TEntity AddWithRetObject(TEntity entity)
        {
            var addEntity = _context.Set<TEntity>().Add(entity);
            _context.SaveChanges();
            return addEntity.Entity;
        }

        public void Add(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
            _context.SaveChanges();
        }

        public void Remove(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
            _context.SaveChanges();

        }

        public void Update(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
            _context.SaveChanges();
        }

        public TEntity GetById(int id)
        {
            return _context.Set<TEntity>().Find(id);
        }

        public List<TEntity> GetAll()
        {
            return _context.Set<TEntity>().ToList();
        }

    }
}
