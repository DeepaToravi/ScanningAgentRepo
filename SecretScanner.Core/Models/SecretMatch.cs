using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecretScanner.Core.Models
{
    public class SecretMatch
    {
        public string FileName { get; set; }
        public int LineNumber { get; set; }
        public string SecretType { get; set; }
        public string Value { get; set; }

    }
}
