using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;
using FirebaseAdmin.Messaging;

namespace nextalk.Ef.Services
{
    public sealed class FirebaseNotificationService(IUnitOfWork unitOfWork) : IPushNotificationService
    {
        public async Task SendAsync(string pushToken, string title,string body,
        Dictionary<string, string>? data = null)
        {
            if (string.IsNullOrWhiteSpace(pushToken))
                return;
            var message = new Message
            {
                Token = pushToken,

                Notification = new FirebaseAdmin.Messaging.Notification
                {
                    Title = title,
                    Body = body
                },

                Data = data
            };

            await FirebaseMessaging
                .DefaultInstance
                .SendAsync(message);
        }
    }
}
