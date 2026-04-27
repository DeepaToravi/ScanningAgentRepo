using SecretScanner.Core.Rules;
using System.Text.RegularExpressions;
using Xunit;

namespace SecretScanner.Tests;

public class DefaultRulesTests
{
    private readonly List<SecretScanner.Core.Models.SecretRule> _rules;

    public DefaultRulesTests()
    {
        _rules = DefaultRules.GetRules();
    }

    private bool Matches(string ruleName, string input)
    {
        var rule = _rules.First(r => r.Name == ruleName);
        return Regex.IsMatch(input, rule.Pattern);
    }

    // ── AWS Key ─────────────────────────────────────────────────────────────

    [Fact]
    public void AwsKey_ValidKey_ShouldMatch()
    {
        Assert.True(Matches("AWS Key", "AKIAIOSFODNN7EXAMPLE"));
    }

    [Fact]
    public void AwsKey_TooShort_ShouldNotMatch()
    {
        Assert.False(Matches("AWS Key", "AKIA123SHORT"));
    }

    [Fact]
    public void AwsKey_WrongPrefix_ShouldNotMatch()
    {
        Assert.False(Matches("AWS Key", "ASIA1234567890ABCDEF"));
    }

    // ── GitHub Token ─────────────────────────────────────────────────────────

    [Fact]
    public void GitHubToken_ValidToken_ShouldMatch()
    {
        Assert.True(Matches("GitHub Token", "ghp_ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghij"));
    }

    [Fact]
    public void GitHubToken_WrongPrefix_ShouldNotMatch()
    {
        Assert.False(Matches("GitHub Token", "gho_ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghij"));
    }

    [Fact]
    public void GitHubToken_TooShort_ShouldNotMatch()
    {
        Assert.False(Matches("GitHub Token", "ghp_SHORT"));
    }

    // ── Password ─────────────────────────────────────────────────────────────

    [Fact]
    public void Password_DoubleQuoted_ShouldMatch()
    {
        Assert.True(Matches("Password", @"password=""mysecret123"""));
    }

    [Fact]
    public void Password_SingleQuoted_ShouldMatch()
    {
        Assert.True(Matches("Password", "password='mysecret123'"));
    }

    [Fact]
    public void Password_WithSpacesAroundEquals_ShouldMatch()
    {
        Assert.True(Matches("Password", @"password = ""mysecret123"""));
    }

    [Fact]
    public void Password_NoBracketsNoMatch_ShouldNotMatch()
    {
        Assert.False(Matches("Password", "password=mysecret123"));
    }

    // ── API Key ──────────────────────────────────────────────────────────────

    [Fact]
    public void ApiKey_ColonFormat_ShouldMatch()
    {
        Assert.True(Matches("API Key", @"api_key: ""ABCDEFGHIJKLMNOP"""));
    }

    [Fact]
    public void ApiKey_EqualsFormat_ShouldMatch()
    {
        Assert.True(Matches("API Key", @"API_KEY=""ABCDEFGHIJKLMNOP123"""));
    }

    [Fact]
    public void ApiKey_ValueTooShort_ShouldNotMatch()
    {
        Assert.False(Matches("API Key", @"api_key: ""SHORT"""));
    }

    // ── Credentials ──────────────────────────────────────────────────────────

    [Fact]
    public void Credentials_UsernameDoubleQuoted_ShouldMatch()
    {
        Assert.True(Matches("Credentials", @"username=""admin"""));
    }

    [Fact]
    public void Credentials_UserSingleQuoted_ShouldMatch()
    {
        Assert.True(Matches("Credentials", "user='john'"));
    }

    [Fact]
    public void Credentials_CaseInsensitive_ShouldMatch()
    {
        Assert.True(Matches("Credentials", @"USERNAME=""ADMIN"""));
    }
}
