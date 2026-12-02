using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Notifications;
using nextalk.Core.Enums;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Services
{
    public interface IUserDeviceService
    {
        Task RegisterAsync(Guid userId, RegisterDeviceDto dto);

        Task RemoveAsync(Guid userId, string pushToken, PushProvider provider);

        Task<List<UserDeviceDto>>GetUserDevicesAsync( Guid userId);

    }
}
