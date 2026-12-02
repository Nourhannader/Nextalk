using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nextalk.Core.Exceptions
{
    public class BadRequestException:AppException
    {
        public BadRequestException(string message):base(message)
        {
            
        }
    }
}
