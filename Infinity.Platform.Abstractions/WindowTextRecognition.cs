namespace Infinity.Platform.Abstractions;

public sealed record WindowTextRecognition(string Text,
    IReadOnlyList<WindowTextWord> Words,
    double Angle = 0);
