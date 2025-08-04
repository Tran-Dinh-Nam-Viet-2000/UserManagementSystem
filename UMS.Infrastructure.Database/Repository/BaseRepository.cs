using Microsoft.EntityFrameworkCore;
using UMS.Shared.Application.Interface;

namespace UMS.Infrastructure.Database.Repository
{
    /// <summary>
    /// Common repository for the system
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly ApplicationDbContext _dbContext;

        public BaseRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Get all data in table
        /// </summary>
        /// <returns></returns>
        public async Task<List<T>> GetAll()
        {
            var datas = await _dbContext.Set<T>().ToListAsync();
            return datas;
        }

        /// <summary>
        /// Get data by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<T?> GetById(int id)
        {
            var data = await _dbContext.Set<T>().FindAsync(id);
            return data;
        }

        /// <summary>
        /// Add data
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Update data
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task UpdateAsync(T entity)
        {
            _dbContext.Set<T>().Update(entity);
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Delete data
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task DeleteAsync(T entity)
        {
            _dbContext.Set<T>().Remove(entity);
            await _dbContext.SaveChangesAsync();
        }
    }
}
