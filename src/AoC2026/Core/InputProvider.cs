using System.Net;

namespace AoC2026.Core;

/// <summary>
/// Loads puzzle input from <c>inputs/dayNN.txt</c> at the repo root.
/// If the file is missing and the <c>AOC_SESSION</c> environment variable is set,
/// the input is downloaded once and cached. Inputs are git-ignored on purpose:
/// Advent of Code asks that personal inputs are not published.
/// </summary>
public static class InputProvider
{
    public const int Year = 2026;

    public static string InputsDir => Path.Combine(FindRepoRoot(), "inputs");

    public static string PathFor(int day) => Path.Combine(InputsDir, $"day{day:D2}.txt");

    public static async Task<string> GetAsync(int day)
    {
        var path = PathFor(day);
        if (!File.Exists(path))
        {
            var session = Environment.GetEnvironmentVariable("AOC_SESSION");
            if (string.IsNullOrWhiteSpace(session))
                throw new FileNotFoundException(
                    $"Input not found: {path}\n" +
                    "Paste your input there, or set the AOC_SESSION env var to auto-download it.");

            Directory.CreateDirectory(InputsDir);
            await File.WriteAllTextAsync(path, await DownloadAsync(day, session.Trim()));
        }

        // Normalize line endings and drop the trailing newline.
        return (await File.ReadAllTextAsync(path)).Replace("\r\n", "\n").TrimEnd('\n');
    }

    private static async Task<string> DownloadAsync(int day, string session)
    {
        var cookies = new CookieContainer();
        cookies.Add(new Uri("https://adventofcode.com"), new Cookie("session", session));
        using var http = new HttpClient(new HttpClientHandler { CookieContainer = cookies });
        // AoC asks automated tools to identify themselves; edit this to point at your repo.
        http.DefaultRequestHeaders.UserAgent.ParseAdd("AoC2026-csharp-runner");

        var url = $"https://adventofcode.com/{Year}/day/{day}/input";
        using var response = await http.GetAsync(url);
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"Download failed ({(int)response.StatusCode}) for {url}. Is the day unlocked and the session cookie valid?");
        return await response.Content.ReadAsStringAsync();
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AoC2026.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? Directory.GetCurrentDirectory();
    }
}
