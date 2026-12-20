using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace Bannerlord.Affinities.Seen;

/// <summary>
/// Runs the work of a hook the game calls on every hover or page, where a fault must never reach
/// the game: a fault shows nothing and is logged once for each hook, not once for each hover.
/// </summary>
public sealed class QuietFault
{
    private readonly ILogger<QuietFault> _logger;
    private readonly HashSet<string> _faultedHooks = new();

    public QuietFault(ILogger<QuietFault> logger)
    {
        _logger = logger;
    }

    public T Run<T>(string hook, Func<T> work, T nothing)
    {
        try
        {
            return work();
        }
        catch (Exception exception)
        {
            if (_faultedHooks.Add(hook))
            {
                _logger.LogError(exception, "Affinities: {Hook} failed and showed nothing; later faults of it are not logged", hook);
            }

            return nothing;
        }
    }
}
