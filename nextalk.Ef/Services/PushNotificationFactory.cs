using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.Services;

namespace nextalk.Ef.Services
{
    public sealed class PushNotificationFactory : IPushNotificationFactory
    {
        private readonly FirebaseNotificationService firebase;
        private readonly OneSignalPushNotificationService oneSignal;
        public PushNotificationFactory(FirebaseNotificationService firebase,OneSignalPushNotificationService oneSignal)
        {
            this.firebase = firebase;
            this.oneSignal = oneSignal;
        }
        public IPushNotificationService Get(PushProvider provider)
        {
            return provider switch
            {
                PushProvider.Firebase =>
                    firebase,

                PushProvider.OneSignal =>
                    oneSignal,

                _ => throw new
                    NotSupportedException(
                        $"Push provider {provider} is not supported.")
            };
        }
    }
}
