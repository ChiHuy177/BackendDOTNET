using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lab_4.Data;
using Lab_4.Repositories.interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab_4.Repositories.implementations
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly LibraryDataContext _libraryDataContext;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepository(LibraryDataContext libraryDataContext)
        {
            _libraryDataContext = libraryDataContext;
            _dbSet = libraryDataContext.Set<TEntity>();
        }

        public async Task AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
            await _libraryDataContext.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            TEntity? entity = await _dbSet.FindAsync(id);
            if (entity is null)
            {
                return false;
            }
            _dbSet.Remove(entity);
            await _libraryDataContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            IQueryable<TEntity> query = _dbSet.AsNoTracking();
            List<TEntity> result = await query.ToListAsync();
            return result;
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            TEntity? entity = await _dbSet.FindAsync(id);
            return entity;
        }


        public async Task UpdateAsync(TEntity entity)
        {
            if (entity is null)
                throw new ArgumentNullException(nameof(entity));

            _libraryDataContext.Attach(entity);
            _libraryDataContext.Entry(entity).State = EntityState.Modified;

            await _libraryDataContext.SaveChangesAsync();
        }
    }
}