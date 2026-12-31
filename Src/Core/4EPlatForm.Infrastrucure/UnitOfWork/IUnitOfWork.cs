

using _4EPlatForm.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;

namespace _4EPlatForm.Infrastrucure.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IGRepository<TEntity> Repository<TEntity>() where TEntity : AuditEntity<Guid>;
        IGRepository<TEntity> LK_Repository<TEntity>() where TEntity : AuditEntity<int>;
        IGRepository<TEntity> ViewRepository<TEntity>() where TEntity : class;

        Task<List<T>> ExecuteStoredProcedureAsync<T>(string procedureName, params object[] parameters) where T : class;

        Task<StoredProcedureMultiResultReader> ExecuteStoredProcedureMultiResultAsync(string storedProcedure, params SqlParameter[] parameters);

        Task<(List<T> Results, int TotalCount)> ExecuteStoredProcedureWithOutputAsync<T>(
       string procedureName,
       SqlParameter[] inputParameters,
       SqlParameter outputParameter) where T : class;

        #region Transaction
        void BeginTransaction();
        void Commit();
        void Rollback();
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
        #endregion

        #region SaveChanges
        Task SaveChangesAsync();
        void SaveChanges();
        #endregion
    }
}
