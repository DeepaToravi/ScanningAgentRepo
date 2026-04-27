using SecretScanner.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecretScanner.Core.Rules
{
    public static class DefaultRules
    {
        public static List<SecretRule> GetRules()
        {
            return new List<SecretRule>
    {
        new SecretRule
        {
            Name = "AWS Key",
            Pattern = @"AKIA[0-9A-Z]{16}"
        },
        new SecretRule
        {
            Name = "GitHub Token",
            Pattern = @"ghp_[A-Za-z0-9]{36}"
        },
        new SecretRule
        {
            Name = "Password",
            Pattern = @"(?i)password""?\s*[:=]\s*[""'].*[""']"
        },

        new SecretRule
        {
            Name = "API Key",
            Pattern = @"(?i)(api[_-]?key)\s*[:=]\s*[""'][A-Za-z0-9_\-]{16,}[""']"
        },

        new SecretRule
        {
            Name = "Credentials",
            Pattern = @"(?i)(username|user)\s*[:=]\s*[""'].*[""']"
        }
    };
        }
    }
}
