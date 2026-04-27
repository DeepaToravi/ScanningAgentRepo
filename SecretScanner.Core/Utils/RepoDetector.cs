using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecretScanner.Core.Utils
{
    public class RepoDetector
    {
        public static string GetRepositoryPath()
        {
            var dir = new DirectoryInfo(Directory.GetCurrentDirectory());

            while (dir != null)
            {
                var gitFolder = Path.Combine(dir.FullName, ".git");

                if (Directory.Exists(gitFolder))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }
            return Directory.GetCurrentDirectory();
        }
    }
}
