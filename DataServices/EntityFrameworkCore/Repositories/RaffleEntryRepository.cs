using Microsoft.EntityFrameworkCore;
using RafflePortal.DataServices.EntityFrameworkCore.Context;
using RafflePortal.DataServices.EntityFrameworkCore.Entities;

namespace RafflePortal.DataServices.EntityFrameworkCore.Repositories
{
    public class RaffleEntryRepository : GenericRepository<RaffleEntry>
    {
        private readonly RafflePortaldbContext _context;
        public RaffleEntryRepository(RafflePortaldbContext context) : base(context)
        {
            _context = context;
        }
        public RaffleEntry AddAndReturnWithRaffleNumber(RaffleEntry entity)
        {
            // CreatedAt ataması
            entity.CreatedAt = DateTime.UtcNow; 
            var addedEntity = _context.Set<RaffleEntry>().Add(entity);
            _context.SaveChanges(); 
            addedEntity.Entity.RaffleNumber = addedEntity.Entity.Id;
            _context.SaveChanges(); // Güncelleme

            return addedEntity.Entity;
        }

    }
}
