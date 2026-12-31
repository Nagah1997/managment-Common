
using _4EPlatForm.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace _4EPlatForm.Infrastrucure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDBContext _context;
        private IDbContextTransaction _transaction;
        public Guid _loggedInUserId;
        public UnitOfWork(AppDBContext context, IHttpContextAccessor _httpContextAccessor)
        {
            _context = context;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            repoistories = new Hashtable();

        }
        Hashtable repoistories;
        public IGRepository<TEntity> Repository<TEntity>() where TEntity : AuditEntity<Guid>
        {
            var key = typeof(TEntity).Name;
            if (!repoistories.ContainsKey(key))
            {
                var repository = new GRepository<TEntity>(_context);
                repoistories.Add(key, repository);
            }
            return repoistories[key] as IGRepository<TEntity>;


        }
        public IGRepository<TEntity> LK_Repository<TEntity>() where TEntity : AuditEntity<int>
        {
            var key = typeof(TEntity).Name;
            if (!repoistories.ContainsKey(key))
            {
                var repository = new GRepository<TEntity>(_context);
                repoistories.Add(key, repository);
            }
            return repoistories[key] as IGRepository<TEntity>;


        }

        public async Task<List<T>> ExecuteStoredProcedureAsync<T>(
            string procedureName,
            params object[] parameters)
            where T : class
        {
            var parameterNames = string.Join(", ",
                parameters
                    .OfType<SqlParameter>()
                    .Select(x => x.ParameterName));

            var sql = $"EXEC {procedureName} {parameterNames}";

            return await _context
                .Set<T>()
                .FromSqlRaw(sql, parameters)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<StoredProcedureMultiResultReader> ExecuteStoredProcedureMultiResultAsync(
            string storedProcedure,
            params SqlParameter[] parameters)
        {
            var command = _context.Database.GetDbConnection().CreateCommand();

            command.CommandText = storedProcedure;
            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null && parameters.Length > 0)
            {
                foreach (var parameter in parameters)
                {
                    command.Parameters.Add(parameter);
                }
            }

            if (command.Connection.State != ConnectionState.Open)
                await command.Connection.OpenAsync();

            var reader = await command.ExecuteReaderAsync();

            return new StoredProcedureMultiResultReader(command, reader);
        }

        internal static async Task<List<T>> MapReaderAsync<T>(
            DbDataReader reader)
            where T : new()
        {
            var result = new List<T>();

            var properties = typeof(T)
                .GetProperties()
                .Where(p => p.CanWrite)
                .ToDictionary(
                    p => p.Name,
                    p => p,
                    StringComparer.OrdinalIgnoreCase);

            while (await reader.ReadAsync())
            {
                var item = new T();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var columnName = reader.GetName(i);

                    if (!properties.TryGetValue(columnName, out var property))
                        continue;

                    if (await reader.IsDBNullAsync(i))
                        continue;

                    var value = reader.GetValue(i);

                    var targetType =
                        Nullable.GetUnderlyingType(property.PropertyType)
                        ?? property.PropertyType;

                    if (value != null && value.GetType() != targetType)
                    {
                        value = Convert.ChangeType(value, targetType);
                    }

                    property.SetValue(item, value);
                }

                result.Add(item);
            }

            return result;
        }

        public IGRepository<TEntity> ViewRepository<TEntity>() where TEntity : class
        {
            var key = typeof(TEntity).Name;
            if (!repoistories.ContainsKey(key))
            {
                var repository = new GRepository<TEntity>(_context);
                repoistories.Add(key, repository);
            }
            return repoistories[key] as IGRepository<TEntity>;
        }

        //public async Task<(List<T> Results, int TotalCount)> ExecuteStoredProcedureWithOutputAsync<T>(
        //string procedureName,
        //SqlParameter[] inputParameters,
        //SqlParameter outputParameter) where T : class
        //{
        //    // 1️⃣ تجميع كل المعاملات (input + output)
        //    var allParameters = new List<SqlParameter>();
        //    allParameters.AddRange(inputParameters);
        //    allParameters.Add(outputParameter);

        //    // 2️⃣ بناء جملة EXEC
        //    var parameterNames = string.Join(", ", allParameters.Select(p => p.ParameterName));
        //    var sql = $"EXEC {procedureName} {parameterNames}";

        //    // 3️⃣ تنفيذ الاستعلام وجلب النتائج
        //    var results = await _context
        //        .Database
        //        .SqlQueryRaw<T>(sql, allParameters.ToArray())
        //        .AsNoTracking()
        //        .ToListAsync();

        //    // 4️⃣ جلب قيمة Output Parameter
        //    var totalCount = outputParameter.Value != DBNull.Value
        //        ? Convert.ToInt32(outputParameter.Value)
        //        : 0;

        //    return (results, totalCount);
        //}

        public async Task<(List<T> Results, int TotalCount)> ExecuteStoredProcedureWithOutputAsync<T>(
    string procedureName,
    SqlParameter[] inputParameters,
    SqlParameter outputParameter) where T : class
        {
            outputParameter.Direction = ParameterDirection.Output;

            var parameters = inputParameters
                .Select(p => p.ParameterName)
                .ToList();

            parameters.Add($"{outputParameter.ParameterName} OUTPUT");

            var sql = $"EXEC {procedureName} {string.Join(", ", parameters)}";

            var allParameters = inputParameters
                .Concat(new[] { outputParameter })
                .ToArray();

            var results = await _context.Database
                .SqlQueryRaw<T>(sql, allParameters)
                .AsNoTracking()
                .ToListAsync();

            var totalCount = outputParameter.Value == DBNull.Value
                ? 0
                : Convert.ToInt32(outputParameter.Value);

            return (results, totalCount);
        }
        #region Transaction
        public void BeginTransaction() => _transaction = _context.Database.BeginTransaction();
        public async Task BeginTransactionAsync() => _transaction = await _context.Database.BeginTransactionAsync();
        public void Commit() => _transaction.Commit();
        public async Task CommitAsync() => await _transaction.CommitAsync();
        public void Rollback() => _transaction?.Rollback();
        public async Task RollbackAsync() => await _transaction.RollbackAsync();

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
        public async Task DisposeAsync()
        {
            await _transaction.DisposeAsync();
            await _context.DisposeAsync();
        }
        #endregion


        #region SaveChanges
        public async void SaveChanges()
        {
            try
            {
                var tablesName = new List<string>() { "MeetingAttachment", "MeetingAttachmentProxy" };
                var entries = _context.ChangeTracker.Entries()
                       .Where(e => (e.Entity is BaseEntity<Guid>) && (
                         e.State == EntityState.Added
                                  || e.State == EntityState.Modified)).ToList();
                foreach (var entityEntry in entries)
                {
                    if (entityEntry.State == EntityState.Modified)
                    {
                        ((AuditEntity<Guid>)entityEntry.Entity).UpdatedOn = DateTime.Now;
                        ((AuditEntity<Guid>)entityEntry.Entity).UpdatedBy = _loggedInUserId;
                        entityEntry.Property("CreatedOn").IsModified = false;
                        entityEntry.Property("CreatedBy").IsModified = false;
                       
                    }

                    if (entityEntry.State == EntityState.Added)
                    {
                        ((AuditEntity<Guid>)entityEntry.Entity).CreatedOn = DateTime.Now;
                        ((AuditEntity<Guid>)entityEntry.Entity).CreatedBy = _loggedInUserId;

                    }
                }
                if (_context.Database.CurrentTransaction == null)
                    BeginTransaction();
                _context.SaveChanges();
                //Commit();
            }
            catch (Exception)
            {
                Rollback();

            }

        }

        public async Task SaveChangesAsync()
        {
            try
            {
                var tablesName = new List<string>() { "MeetingAttachment", "MeetingAttachmentProxy" };
                var entries = _context.ChangeTracker.Entries()
                    .Where(e => (e.Entity is BaseEntity<Guid>) && (
                         e.State == EntityState.Added
                         || e.State == EntityState.Modified)).ToList();
                foreach (var entityEntry in entries)
                {
                    if (entityEntry.State == EntityState.Modified)
                    {
                        ((AuditEntity<Guid>)entityEntry.Entity).UpdatedOn = DateTime.Now;
                        ((AuditEntity<Guid>)entityEntry.Entity).UpdatedBy = _loggedInUserId;
                        entityEntry.Property("CreatedOn").IsModified = false;
                        entityEntry.Property("CreatedBy").IsModified = false;

                    }
                    if (entityEntry.State == EntityState.Added)
                    {
                        ((AuditEntity<Guid>)entityEntry.Entity).CreatedOn = DateTime.Now;
                        ((AuditEntity<Guid>)entityEntry.Entity).CreatedBy = _loggedInUserId;

                    }
                }
                if (_context.Database.CurrentTransaction == null)
                    await BeginTransactionAsync();
                await _context.SaveChangesAsync();
                //Commit();
            }
            catch (Exception ex)
            {
                await RollbackAsync();

            }

        }
        #endregion

        void AddProperty(ExpandoObject expando, string propertyName, object value)
        {
            // Cast ExpandoObject to IDictionary to add properties dynamically
            var expandoDict = (IDictionary<string, object>)expando;
            expandoDict[propertyName] = value;
        }
        private Guid GetPropertyValueAsGuid(object entity, string propertyName)
        {
            if (entity.GetType().GetProperty(propertyName) != null)
            {
                return (Guid)(entity.GetType().GetProperty(propertyName)?.GetValue(entity) ?? default(Guid));
            }
            return default(Guid);
        }

    }
}
