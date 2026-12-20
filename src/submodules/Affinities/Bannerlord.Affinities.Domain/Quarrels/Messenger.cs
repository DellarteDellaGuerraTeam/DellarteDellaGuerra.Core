namespace Bannerlord.Affinities.Domain.Quarrels;

/// <summary>What a messenger comes to the player about.</summary>
public enum MessengerKind
{
    /// <summary>A man of the player's livery is at law and asks his maintenance. Subject: the quarrel.</summary>
    HisManAtLaw,

    /// <summary>A house quarrels with the player over his manor or office. Subject: the quarrel.</summary>
    HisHoldingContested,

    /// <summary>Two houses bring their quarrel before the player's court. Subject: the quarrel.</summary>
    QuarrelBeforeHisCourt,

    /// <summary>A lord offers the player his livery. Subject: the lord's house.</summary>
    LiveryOffered,

    /// <summary>A lord would dub the player knight. Subject: the lord's house.</summary>
    KnighthoodOffered,

    /// <summary>A house seeks the player's fee. Subject: the house.</summary>
    SuitorSeeksFee
}

/// <summary>
/// A messenger who has come to the player and waits for his answer. He is shown no sooner than
/// ShowAfterDay (put off when the player sends him away for now) and goes when his matter lapses,
/// on LapseDay or sooner when the matter itself is gone.
/// </summary>
public sealed record Messenger(int Id, MessengerKind Kind, string SubjectId, float ArrivedDay, float ShowAfterDay, float LapseDay)
{
    public bool IsAboutAQuarrel =>
        Kind == MessengerKind.HisManAtLaw || Kind == MessengerKind.HisHoldingContested || Kind == MessengerKind.QuarrelBeforeHisCourt;
}
