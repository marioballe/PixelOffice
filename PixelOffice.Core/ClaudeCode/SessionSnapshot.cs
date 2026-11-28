using PixelOffice.Core.Activity;

namespace PixelOffice.Core.ClaudeCode;

/// <summary>A transcript with activity today and its most recent event at snapshot time.</summary>
/// <param name="Source">Whose transcript it is.</param>
/// <param name="LastEvent">Latest normalized event, or <c>null</c> when the transcript holds none yet.</param>
public sealed record SessionSnapshot(TranscriptSource Source, ActivityEvent? LastEvent);
