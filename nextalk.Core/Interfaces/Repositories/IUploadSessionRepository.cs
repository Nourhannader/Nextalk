using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface IUploadSessionRepository:IBaseRepository<UploadSession,Guid>
    {
        Task<List<UploadSession>> GetExpiredSessionsAsync(DateTime expiredBefore);
        void Remove(UploadSession uploadSession);
    }
}
