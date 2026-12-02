using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;

namespace nextalk.Core.Interfaces.Services
{
    public interface IPushNotificationFactory
    {
        IPushNotificationService Get(PushProvider provider);
    }
}
