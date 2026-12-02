using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nextalk.Core.Interfaces.Services
{
    public interface IPushNotificationService
    {
        Task SendAsync(string pushToken,string title,string body,
        Dictionary<string, string>? data = null);
    }
}
