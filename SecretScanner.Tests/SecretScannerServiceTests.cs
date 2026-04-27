using SecretScanner.Core.Scanner.Service;
using Xunit;

namespace SecretScanner.Tests;

public class SecretScannerServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly SecretScannerService _sut;

    public SecretScannerServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"SecretScannerTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempDir);
        _sut = new SecretScannerService();
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    private string WriteFile(string fileName, string content)
    {
        var path = Path.Combine(_tempDir, fileName);
        File.WriteAllText(path, content);
        return path;
    }

    // ── No secrets ───────────────────────────────────────────────────────────

    [Fact]
    public void NoSecrets_CleanFile_ReturnsEmptyList()
    {
        WriteFile("clean.txt", "Hello, world! Nothing secret here.");

        var results = _sut.ScanSecret(_tempDir);

        Assert.Empty(results);
    }

    // ── AWS Key ──────────────────────────────────────────────────────────────

    [Fact]
    public void AwsKey_FoundInFile_ReturnsMatch()
    {
        WriteFile("config.env", "AWS_ACCESS_KEY=AKIAIOSFODNN7EXAMPLE");

        var results = _sut.ScanSecret(_tempDir);

        Assert.Single(results);
        Assert.Equal("AWS Key", results[0].SecretType);
        Assert.Equal(1, results[0].LineNumber);
        Assert.Equal("AKIAIOSFODNN7EXAMPLE", results[0].Value);
    }

    // ── GitHub Token ─────────────────────────────────────────────────────────

    [Fact]
    public void GitHubToken_FoundInFile_ReturnsMatch()
    {
        WriteFile("deploy.sh", "TOKEN=ghp_ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghij");

        var results = _sut.ScanSecret(_tempDir);

        Assert.Single(results);
        Assert.Equal("GitHub Token", results[0].SecretType);
    }

    // ── Password ─────────────────────────────────────────────────────────────

    [Fact]
    public void Password_FoundInJson_ReturnsMatch()
    {
        WriteFile("appsettings.json", "{ \"password\": \"super_secret\" }");

        var results = _sut.ScanSecret(_tempDir);

        Assert.Contains(results, r => r.SecretType == "Password");
    }

    // ── Multiple secrets ─────────────────────────────────────────────────────

    [Fact]
    public void MultipleSecrets_DifferentFiles_ReturnsAllMatches()
    {
        WriteFile("aws.txt", "key=AKIAIOSFODNN7EXAMPLE");
        WriteFile("github.txt", "token=ghp_ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghij");

        var results = _sut.ScanSecret(_tempDir);

        Assert.Equal(2, results.Count);
        Assert.Contains(results, r => r.SecretType == "AWS Key");
        Assert.Contains(results, r => r.SecretType == "GitHub Token");
    }

    // ── Correct file / line metadata ─────────────────────────────────────────

    [Fact]
    public void SecretOnLine3_ReportsCorrectLineNumber()
    {
        WriteFile("multi.txt", "line1\nline2\npassword=\"secret123\"\nline4");

        var results = _sut.ScanSecret(_tempDir);

        var match = Assert.Single(results, r => r.SecretType == "Password");
        Assert.Equal(3, match.LineNumber);
    }

    [Fact]
    public void SecretFound_ReportsCorrectFileName()
    {
        var file = WriteFile("myconfig.cfg", "password=\"secret\"");

        var results = _sut.ScanSecret(_tempDir);

        Assert.Contains(results, r => r.FileName == file);
    }

    // ── Nested subdirectory ──────────────────────────────────────────────────

    [Fact]
    public void Secret_InSubdirectory_IsDetected()
    {
        var sub = Path.Combine(_tempDir, "subdir");
        Directory.CreateDirectory(sub);
        File.WriteAllText(Path.Combine(sub, "deep.txt"), "key=AKIAIOSFODNN7EXAMPLE");

        var results = _sut.ScanSecret(_tempDir);

        Assert.Single(results);
    }

    // ── API Key ──────────────────────────────────────────────────────────────

    [Fact]
    public void ApiKey_FoundInFile_ReturnsMatch()
    {
        WriteFile("service.yaml", "api_key: \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\"");

        var results = _sut.ScanSecret(_tempDir);

        Assert.Contains(results, r => r.SecretType == "API Key");
    }
}
