using System.Diagnostics;

namespace Shared.Telemetry;

public static class StudioActivitySource
{
    public const string Name = "MusicJam.Studio";
    public static readonly ActivitySource Source = new(Name);
}