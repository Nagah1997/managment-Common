using System.Data.Common;

namespace _4EPlatForm.Infrastrucure.UnitOfWork
{
    public sealed class StoredProcedureMultiResultReader : IAsyncDisposable
    {
        private readonly DbCommand _command;
        private readonly DbDataReader _reader;
        private bool _hasReadFirstResult;

        internal StoredProcedureMultiResultReader(DbCommand command, DbDataReader reader)
        {
            _command = command;
            _reader = reader;
        }

        public async Task<List<T>> ReadNextAsync<T>() where T : new()
        {
            if (_hasReadFirstResult)
            {
                if (!await _reader.NextResultAsync())
                    return new List<T>();
            }
            else
            {
                _hasReadFirstResult = true;
            }

            return await UnitOfWork.MapReaderAsync<T>(_reader);
        }

        public async ValueTask DisposeAsync()
        {
            await _reader.DisposeAsync();
            await _command.DisposeAsync();
        }
    }
}
