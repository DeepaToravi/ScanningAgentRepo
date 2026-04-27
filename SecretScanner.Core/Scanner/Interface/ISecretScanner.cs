using SecretScanner.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecretScanner.Core.Scanner.Interface
{
    public interface ISecretScanner
    {
        List<SecretMatch> ScanSecret(string? path = null);
        List<SecretMatch> ScanFiles(IEnumerable<string> filePaths);
    }
}
