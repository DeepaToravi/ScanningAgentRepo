using SecretScanner.Core.Models;
using SecretScanner.Core.Rules;
using SecretScanner.Core.Scanner.Interface;
using SecretScanner.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SecretScanner.Core.Scanner.Service
{
    public class SecretScannerService : ISecretScanner
    {
        private static readonly HashSet<string> ExcludedFolders = new(StringComparer.OrdinalIgnoreCase)
        {
            ".git", "bin", "obj", "node_modules", ".vs", "publish"
        };

        public List<SecretMatch> ScanSecret(string? path = null)
        {
            var repoPath = path ?? RepoDetector.GetRepositoryPath();

            var files = Directory.GetFiles(repoPath, "*.*", SearchOption.AllDirectories)
                .Where(f => !f.Split(Path.DirectorySeparatorChar)
                              .Any(part => ExcludedFolders.Contains(part)))
                .ToArray();

            return ScanFiles(files);
        }

        public List<SecretMatch> ScanFiles(IEnumerable<string> filePaths)
        {
            var results = new List<SecretMatch>();
            var rules = DefaultRules.GetRules();

            foreach (var file in filePaths)
            {
                try
                {
                    var lines = File.ReadAllLines(file);

                    for (int i = 0; i < lines.Length; i++)
                    {
                        foreach (var rule in rules)
                        {
                            var match = Regex.Match(lines[i], rule.Pattern);

                            if (match.Success)
                            {
                                results.Add(new SecretMatch
                                {
                                    FileName = file,
                                    LineNumber = i + 1,
                                    SecretType = rule.Name,
                                    Value = match.Value
                                });
                            }
                        }
                    }
                }
                catch
                {
                    // Ignore binary or locked files
                }
            }

            return results;
        }

       

   
    }
}
     
