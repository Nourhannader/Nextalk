using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface IStoredFileRepository
    {
        Task AddAsync(StoredFile file);

        Task AddRangeAsync(IEnumerable<StoredFile> files);

        Task<StoredFile?> GetByIdAsync(Guid id);

        Task<List<StoredFile>> GetFilesForCleanupAsync(DateTime deletedBefore, int batchSize);

        Task<StoredFile?> GetByStorageKeyAsync(string storageKey);


        Task<StoredFile?> GetForProcessingAsync( Guid fileId);

        Task<List<StoredFile>> GetPendingFilesAsync(int take );

        Task<bool> TryStartProcessingAsync(Guid fileId, DateTime now);

        void Update(StoredFile file);

        void Delete(StoredFile file);
    }
}
