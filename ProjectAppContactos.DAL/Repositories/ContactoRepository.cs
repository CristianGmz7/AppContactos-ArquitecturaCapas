using Microsoft.EntityFrameworkCore;
using ProjectAppContactos.DAL.DataContext;
using ProjectAppContactos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAppContactos.DAL.Repositories
{
    public class ContactoRepository : IGenericRepository<Contacto>
    {
        private readonly AppDbContext _dbContext;
        public ContactoRepository(AppDbContext context)
        {
            _dbContext = context;
        }

        public async Task<int> Delete(Guid id)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    Contacto contacto = _dbContext.Contactos.First(c => c.Id == id);
                    _dbContext.Contactos.Remove(contacto);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return 200;
                }
                catch (Exception e)
                {
                    await transaction.RollbackAsync();
                    return 500;
                }
            }
        }

        public async Task<Contacto> Get(Guid id)
        {
            Contacto contacto = await _dbContext.Contactos.FindAsync(id) ?? new Contacto { };
            return contacto;
        }

        public async Task<IQueryable<Contacto>> GetAll()
        {
            List<Contacto> contactos = await _dbContext.Contactos.ToListAsync();
            return contactos.AsQueryable();
        }

        public async Task<int> Insert(Contacto entity)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    _dbContext.Contactos.Add(entity);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return 200;
                }
                catch (Exception e)
                {
                    await transaction.RollbackAsync();
                    return 500;
                }
            }
        }

        public async Task<int> Update(Contacto entity)
        {
            using(var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    _dbContext.Contactos.Update(entity);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return 200;
                }
                catch(Exception e)
                {
                    await transaction.RollbackAsync();
                    return 500;
                }
            }
        }
    }
}
