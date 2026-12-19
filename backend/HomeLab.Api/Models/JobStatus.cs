namespace HomeLab.Api.Models;

/// <summary>The five job statuses and the only moves allowed between them.</summary>
public static class JobStatus
{
    public const string Created = "created";
    public const string Assigned = "assigned";
    public const string Started = "started";
    public const string Completed = "completed";
    public const string Failed = "failed";

    // Which status can go to which. Completed and Failed are final.
    private static readonly Dictionary<string, string[]> Allowed = new()
    {
        [Created]   = new[] { Assigned },
        [Assigned]  = new[] { Assigned, Started },
        [Started]   = new[] { Completed, Failed },
        [Completed] = Array.Empty<string>(),
        [Failed]    = Array.Empty<string>(),
    };

    public static bool CanMove(string from, string to) =>
        Allowed.TryGetValue(from, out var next) && next.Contains(to);
}