using SecretScanner.Core.Scanner.Service;
using SecretScanner.Core.Utils;

// Usage:
//   SecretScanner.CLI.exe                        → scan repo root (auto-detected)
//   SecretScanner.CLI.exe --path D:\my\repo      → scan specific directory
//   SecretScanner.CLI.exe --staged               → scan only git-staged files (for pre-commit hook)

var stagedOnly = args.Contains("--staged");
var pathIndex = Array.IndexOf(args, "--path");
var explicitPath = pathIndex >= 0 && pathIndex + 1 < args.Length ? args[pathIndex + 1] : null;

var scanner = new SecretScannerService();
List<SecretScanner.Core.Models.SecretMatch> results;

if (stagedOnly)
{
    var repoRoot = explicitPath ?? RepoDetector.GetRepositoryPath();
    var stagedFiles = StagedFileScanner.GetStagedFiles(repoRoot);


    if (stagedFiles.Count == 0)
    {
        Console.WriteLine("No staged files to scan.");
        Environment.Exit(0);
    }

    Console.WriteLine($"Scanning {stagedFiles.Count} staged file(s)...");
    results = scanner.ScanFiles(stagedFiles);
}
else
{
    var scanPath = explicitPath ?? RepoDetector.GetRepositoryPath();

    if (!Directory.Exists(scanPath))
    {
        Console.Error.WriteLine($"Error: Directory not found: {scanPath}");
        Environment.Exit(2);
    }

    Console.WriteLine($"Scanning: {scanPath}");
    results = scanner.ScanSecret(scanPath);
}

if (results.Any())
{
    Console.WriteLine("\nSecrets Detected:");

    foreach (var item in results)
    {
        Console.WriteLine($"  [{item.SecretType}]  {item.FileName}  line {item.LineNumber}");
        Console.WriteLine($"    Value: {item.Value}");
    }

    Console.WriteLine($"\nTotal: {results.Count} secret(s) found. Commit blocked.");
    Environment.Exit(1);
}
else
{
    Console.WriteLine("No secrets found.");
    Environment.Exit(0);
}
