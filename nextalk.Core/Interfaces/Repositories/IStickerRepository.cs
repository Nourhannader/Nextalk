using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface IStickerRepository:IBaseRepository<Sticker, Guid>
    {
        Task<List<Sticker>> GetByPackIdAsync(Guid stickerPackId);
        Task<List<Sticker>> GetAllAsync();
        Task DeleteAsync(Sticker sticker);

        Task<bool> ExistsAsync(Guid stickerId);
    }
}
