namespace TheKrystalShip.KGSM.Engine.Journal;

/// <summary>
/// Who drove an action and through which surface (<c>systems/events/provenance.md</c>), and, for an action an
/// assistant took, the conversation it came from and whether a person attended the run. Every half is
/// repeated, never vouched for, and never invented: an actor that is not <c>provider:name</c>, an origin
/// outside the closed set and a conversation id that is not a plain token are dropped to null, the
/// conversation and the attendance are dropped when the origin is not <c>assistant</c>, and an absent half
/// stays null.
/// </summary>
public readonly record struct Provenance(string? Actor, string? Origin, string? Conversation = null, bool? Attended = null)
{
    /// <summary>The surfaces an action can come through.</summary>
    public static IReadOnlyList<string> Origins { get; } =
        ["ui", "assistant", "discord", "api", "notification", "system", "reactor"];

    /// <summary>The only origin a conversation and an attendance belong to.</summary>
    public const string AssistantOrigin = "assistant";

    /// <summary>The longest conversation id the journal accepts.</summary>
    public const int ConversationMaxLength = 200;

    public static Provenance None => default;

    /// <summary>An actor of the form <c>provider:name</c>, both halves present, or null.</summary>
    public static string? NormalizeActor(string? actor)
    {
        if (string.IsNullOrWhiteSpace(actor)) return null;

        int colon = actor.IndexOf(':', StringComparison.Ordinal);
        return colon > 0 && colon < actor.Length - 1 && actor.IndexOf(':', colon + 1) < 0 ? actor : null;
    }

    /// <summary>An origin from the closed set, or null.</summary>
    public static string? NormalizeOrigin(string? origin) =>
        origin is not null && Origins.Contains(origin, StringComparer.Ordinal) ? origin : null;

    /// <summary>
    /// A conversation id of one to <see cref="ConversationMaxLength"/> characters with no control character and
    /// no whitespace, or null.
    /// </summary>
    public static string? NormalizeConversation(string? conversation) =>
        conversation is { Length: > 0 and <= ConversationMaxLength } && !conversation.Any(c => char.IsControl(c) || char.IsWhiteSpace(c))
            ? conversation
            : null;

    /// <summary>An attendance spelled <c>true</c> or <c>false</c> (any case), or null.</summary>
    public static bool? ParseAttended(string? attended) =>
        attended is null ? null
        : attended.Equals("true", StringComparison.OrdinalIgnoreCase) ? true
        : attended.Equals("false", StringComparison.OrdinalIgnoreCase) ? false
        : null;

    /// <summary>The provenance with each half normalised.</summary>
    public Provenance Normalized()
    {
        string? origin = NormalizeOrigin(Origin);
        bool assistant = origin == AssistantOrigin;
        return new(NormalizeActor(Actor), origin, assistant ? NormalizeConversation(Conversation) : null, assistant ? Attended : null);
    }

    /// <summary>Whether a supplied half was dropped by normalisation.</summary>
    public bool DropsAnything
    {
        get
        {
            Provenance normalized = Normalized();
            return (Actor is not null && normalized.Actor is null)
                || (Origin is not null && normalized.Origin is null)
                || (Conversation is not null && normalized.Conversation is null)
                || (Attended is not null && normalized.Attended is null);
        }
    }

    /// <summary>
    /// Sets the environment a process the engine runs inherits its provenance through:
    /// <c>KGSM_EVENT_ACTOR</c>, <c>KGSM_EVENT_ORIGIN</c>, <c>KGSM_EVENT_CONVERSATION</c> and
    /// <c>KGSM_EVENT_ATTENDED</c>, each only when it is set.
    /// </summary>
    public void ExportTo(IDictionary<string, string> environment)
    {
        if (Actor is { } actor) environment["KGSM_EVENT_ACTOR"] = actor;
        if (Origin is { } origin) environment["KGSM_EVENT_ORIGIN"] = origin;
        if (Conversation is { } conversation) environment["KGSM_EVENT_CONVERSATION"] = conversation;
        if (Attended is { } attended) environment["KGSM_EVENT_ATTENDED"] = attended ? "true" : "false";
    }
}
