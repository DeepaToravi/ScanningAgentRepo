using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecretScanner.Core.Models
{
    public class SecretRule
    {
        public string Name { get; set; }
        public string Pattern { get; set; }
        public string Severity { get; set; }
    }
}
