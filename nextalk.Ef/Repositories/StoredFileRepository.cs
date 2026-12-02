using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Models;
using nextalk.Ef.Data;
using Microsoft.EntityFrameworkCore;

namespace nextalk.Ef.Repositories
{
    public class StoredFileRepository(ApplicationDbContext context) : IStoredFileRepository
    {

        public async Task AddAsync(StoredFile file)
        {
            await context.StoredFiles.AddAsync(file);
        }

        public async Task AddRangeAsync(IEnumerable<StoredFile> files)
        {
           await context.StoredFiles.AddRangeAsync(files);
        }

        public  void Delete(StoredFile file)
        {
           context.StoredFiles.Remove(file);

        }

        public Task<StoredFile?> GetByIdAsync(Guid id)
        {
            return context.StoredFiles.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<List<StoredFile>> GetFilesForCleanupAsync(DateTime deletedBefore, int batchSize)
        {
            return await context.StoredFiles
            .Where(x =>
                x.IsDeleted &&
                !x.IsPhysicallyDeleted &&
                x.DeletedAt.HasValue &&
                x.DeletedAt.Value <= deletedBefore)
            .OrderBy(x => x.DeletedAt)
            .Take(batchSize)
            .ToListAsync();
        }

        public async Task<StoredFile?> GetForProcessingAsync( Guid fileId)
        {
            return await context.StoredFiles
                .Include(x => x.ThumbnailFile)
                .Include(x => x.MessageAttachments)
                    .ThenInclude(x => x.Message)
                .FirstOrDefaultAsync(
                    x => x.Id == fileId &&
                         !x.IsDeleted);
        }

        public async Task<List<StoredFile>> GetPendingFilesAsync( int take)
        {
            return await context.StoredFiles
                .Where(x =>
                   !x.IsDeleted &&
                    x.ProcessingStatus ==
                        FileProcessingStatus.Pending)
                .OrderBy(x => x.CreatedAt)
                .Take(take)
                .ToListAsync();
        }
        public void Update(StoredFile file)
        {
            context.StoredFiles.Update(file);
        }

        public async Task<StoredFile?> GetByStorageKeyAsync(string storageKey)
        {
            return await context.StoredFiles
           .FirstOrDefaultAsync(x =>
               x.StorageKey == storageKey);
        }

        public async Task<bool> TryStartProcessingAsync( Guid fileId, DateTime now)
        {
            var affectedRows = await context.StoredFiles
                .Where(x =>
                    x.Id == fileId &&
                    (x.ProcessingStatus == FileProcessingStatus.Pending ||
                     x.ProcessingStatus == FileProcessingStatus.Failed))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        x => x.ProcessingStatus,
                        FileProcessingStatus.Processing)
                    .SetProperty(
                        x => x.ProcessingStartedAt,
                        now)
                    .SetProperty(
                        x => x.ProcessingCompletedAt,
                        (DateTime?)null)
                    .SetProperty(
                        x => x.ProcessingError,
                        (string?)null));

            return affectedRows == 1;
        }
    }
}
