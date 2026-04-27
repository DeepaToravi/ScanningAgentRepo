using System.Diagnostics;

namespace SecretScanner.Core.Utils
{
    public static class StagedFileScanner
    {
        /// <summary>
        /// Returns absolute paths of files currently staged for commit (git diff --cached --name-only).
        /// </summary>
        public static List<string> GetStagedFiles(string repoRoot)
        {
            var psi = new ProcessStartInfo("git", "diff --cached --name-only --diff-filter=ACMR")
            {
                WorkingDirectory = repoRoot,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi)!;
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            return output
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(f => Path.Combine(repoRoot, f.Trim().Replace('/', Path.DirectorySeparatorChar)))
                .Where(File.Exists)
                .ToList();
        }
    }
}
