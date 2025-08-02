using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppRinhaWorker._4___CrossCutting.Settings
{
    public class PaymentProcessorSettings
    {
        public string DefaultBaseUrl { get; set; }
        public string FallbackBaseUrl { get; set; }
    }
}
