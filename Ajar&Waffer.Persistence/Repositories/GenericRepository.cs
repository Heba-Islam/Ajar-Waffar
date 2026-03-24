using Ajar_Waffer.Domain.Entities;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence.Repositories
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly Ajar_WafferDbContext _context;

        public GenericRepository(Ajar_WafferDbContext context)
            => _context = context;

        public async Task<IEnumerable<TEntity>> GetAllAsync()
            => await _context.Set<TEntity>().ToListAsync();

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification)
        {
            var query = SpecificationEvaluator
                .GetQuery(_context.Set<TEntity>().AsQueryable(), specification);
            return await query.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(TKey id)
            => await _context.Set<TEntity>().FindAsync(id);

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification)
        {
            var query = SpecificationEvaluator
                .GetQuery(_context.Set<TEntity>().AsQueryable(), specification);
            return await query.FirstOrDefaultAsync();
        }

        public async Task AddAsync(TEntity entity)
            => await _context.Set<TEntity>().AddAsync(entity);

        public void Update(TEntity entity)
            => _context.Set<TEntity>().Update(entity);

        public void Delete(TEntity entity)
            => _context.Set<TEntity>().Remove(entity);

        public async Task<int> CountAsync(ISpecification<TEntity, TKey> specification)
        {
            return await SpecificationEvaluator
                .GetQuery(_context.Set<TEntity>().AsQueryable(), specification)
                .CountAsync();
        }
    }
}
