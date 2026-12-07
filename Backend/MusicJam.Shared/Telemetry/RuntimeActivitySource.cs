using System.Diagnostics;

namespace Shared.Telemetry;

public static class RuntimeActivitySource
{
    public const string Name = "MusicJam.Runtime";
    public static readonly ActivitySource Source = new(Name);

    public static class Activity
    {
        public const string Name = "MusicJam.Runtime";
    }
}