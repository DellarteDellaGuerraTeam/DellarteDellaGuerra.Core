namespace Bannerlord.Affinities.Adapters;

/// <summary>
/// What the lists behind an <see cref="IdIndex{T}"/> looked like when it was asked: whose lists
/// they are, the moment, and how long each was.
/// </summary>
public readonly record struct IdIndexStamp(object Owner, double Moment, int Count, int OtherCount);
