using CommunityFabs.NET.Common;
using CommunityFabs.NET.Common.Models;

namespace CommunityFabs.NET;

/// <summary>
/// The credentials a client currently holds. Every area client built from one
/// <see cref="PlayFabApiClient"/> shares this instance, so a login performed through
/// any of them is immediately visible to all the others.
/// </summary>
/// <remarks>
/// <para>
/// The older SDK's equivalent is a bag of five independent settable properties, so a
/// reader can observe a login halfway applied: a new entity token alongside an old
/// entity id. Here the five values live in one immutable snapshot behind a single
/// field, so an update is atomic with respect to readers and a reader always sees a
/// matching set.
/// </para>
/// <para>
/// Replacing the credential set is the job of the calls that establish them; callers
/// construct one, read it, or call <see cref="ForgetCredentials"/>.
/// </para>
/// </remarks>
public sealed class PlayFabAuthContext
{
    private Snapshot _snapshot = Snapshot.Empty;

    /// <summary> Creates an unauthenticated context. </summary>
    public PlayFabAuthContext()
    {
    }

    public PlayFabAuthContext(
        string? clientSessionTicket = null,
        string? entityToken = null,
        string? playFabId = null,
        string? entityId = null,
        string? entityType = null)
    {
        _snapshot = new Snapshot(clientSessionTicket, entityToken, playFabId, entityId, entityType);
    }

    /// <summary> Allows access to the Client API. </summary>
    public string? ClientSessionTicket => Read().ClientSessionTicket;

    /// <summary> Allows access to most entity APIs. </summary>
    public string? EntityToken => Read().EntityToken;

    /// <summary> The master player entity id. </summary>
    public string? PlayFabId => Read().PlayFabId;

    /// <summary>
    /// The title player entity id, unless replaced with a related entity. For server
    /// calls this is the title id, unless replaced with a related entity.
    /// </summary>
    public string? EntityId => Read().EntityId;

    /// <summary> Describes the type of entity identified by <see cref="EntityId"/>. </summary>
    public string? EntityType => Read().EntityType;

    /// <summary> Whether a call requiring a client session ticket can be made. </summary>
    public bool IsClientLoggedIn() => Read().ClientSessionTicket is { Length: > 0 };

    /// <summary> Whether a call requiring an entity token can be made. </summary>
    public bool IsEntityLoggedIn() => Read().EntityToken is { Length: > 0 };

    /// <summary>
    /// Drops every credential. The next call requiring one throws
    /// <see cref="PlayFabAuthenticationException"/> until the caller logs in again.
    /// </summary>
    public void ForgetCredentials() => Volatile.Write(ref _snapshot, Snapshot.Empty);

    /// <summary>
    /// Replaces the whole credential set in one write. Internal so that the only
    /// writers are the login calls in this assembly, which is what keeps the
    /// half-applied update the older type allows from happening here.
    /// </summary>
    internal void Replace(
        string? clientSessionTicket = null,
        string? entityToken = null,
        string? playFabId = null,
        string? entityId = null,
        string? entityType = null)
        => Volatile.Write(ref _snapshot,
            new Snapshot(clientSessionTicket, entityToken, playFabId, entityId, entityType));

    /// <summary>
    /// Swaps the entity credentials while leaving the client session ticket and player id
    /// alone. This is what <c>GetEntityToken</c> means: it adds an entity identity to an
    /// existing login rather than replacing it, so a full write would silently drop the
    /// ticket that made the call possible.
    /// </summary>
    internal void AdoptEntityToken(string? entityToken, string? entityId, string? entityType)
        => Volatile.Write(ref _snapshot, Read() with
        {
            EntityToken = entityToken,
            EntityId = entityId,
            EntityType = entityType,
        });

    /// <summary>
    /// Adopts the credentials a per-request context already carries. The older SDK lets
    /// any request override the client's context by setting
    /// <see cref="PlayFabRequestCommon.AuthenticationContext"/>; honouring that keeps
    /// the override working without putting the mutable legacy type on this API.
    /// </summary>
    internal static PlayFabAuthContext FromLegacyContext(PlayFabAuthenticationContext legacy)
    {
        var context = new PlayFabAuthContext();
        context._snapshot = new Snapshot(
            legacy.ClientSessionTicket,
            legacy.EntityToken,
            legacy.PlayFabId,
            legacy.EntityId,
            legacy.EntityType);

        return context;
    }

    /// <summary>
    /// Reads every credential in one go, so a stage sees a consistent set rather than
    /// five reads that could straddle a login.
    /// </summary>
    internal Snapshot Read() => Volatile.Read(ref _snapshot);

    internal sealed record Snapshot(
        string? ClientSessionTicket,
        string? EntityToken,
        string? PlayFabId,
        string? EntityId,
        string? EntityType)
    {
        internal static readonly Snapshot Empty = new Snapshot(null, null, null, null, null);
    }
}
