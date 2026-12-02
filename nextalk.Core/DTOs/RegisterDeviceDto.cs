using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;

namespace nextalk.Core.DTOs
{
    public class RegisterDeviceDto
    {
        public string PushToken { get; set; } = string.Empty;

        public PushProvider Provider { get; set; }

        public DeviceType DeviceType { get; set; }

        public string? DeviceName { get; set; }
    }
}
