using System;
using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Mastonet.Entities;

/// <summary>
/// Represents a user of Mastodon and their associated profile
/// </summary>
public sealed record Account
{
    // Base Attributes

    /// <summary>
    /// The account id.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// The username of the account, not including domain.
    /// </summary>
    [JsonPropertyName("username")]
    public string UserName { get; init; } = string.Empty;

    /// <summary>
    /// The Webfinger account URI. Equal to username for local users, or username@domain for remote users.
    /// </summary>
    [JsonPropertyName("acct")]
    public string AccountName { get; init; } = string.Empty;

    /// <summary>
    /// The location of the user's profile page.
    /// </summary>
    [JsonPropertyName("url")]
    public string? ProfileUrl { get; init; }

    /// <summary>
    /// The user’s ActivityPub actor identifier (used for federation).
    /// </summary>
    [JsonPropertyName("uri")]
    public string? ProfileUri { get; init; }

    // Display attributes

    /// <summary>
    /// The profile's display name.
    /// </summary>
    [JsonPropertyName("display_name")]
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>
    /// The profile's bio / description.
    /// </summary>
    [JsonPropertyName("note")]
    public string Note { get; init; } = string.Empty;

    /// <summary>
    /// An image icon that is shown next to statuses and in the profile.
    /// </summary>
    [JsonPropertyName("avatar")]
    public string AvatarUrl { get; init; } = string.Empty;

    /// <summary>
    /// A static version of the avatar. Equal to avatar if its value is a static image; different if avatar is an animated GIF.
    /// </summary>
    [JsonPropertyName("avatar_static")]
    public string StaticAvatarUrl { get; init; } = string.Empty;

    /// <summary>
    /// A textual description of the avatar image.
    /// </summary>
    [JsonPropertyName("avatar_description")]
    public string AvatarDescription { get; init; } = string.Empty;

    /// <summary>
    /// An image banner that is shown above the profile and in profile cards.
    /// </summary>
    [JsonPropertyName("header")]
    public string HeaderUrl { get; init; } = string.Empty;

    /// <summary>
    /// A static version of the header. Equal to header if its value is a static image; different if header is an animated GIF.
    /// </summary>
    [JsonPropertyName("header_static")]
    public string StaticHeaderUrl { get; init; } = string.Empty;

    /// <summary>
    /// A textual description of the header image.
    /// </summary>
    [JsonPropertyName("header_description")]
    public string HeaderDescription { get; init; } = string.Empty;

    /// <summary>
    /// Whether the account manually approves follow requests.
    /// </summary>
    [JsonPropertyName("locked")]
    public bool Locked { get; init; }

    /// <summary>
    /// Custom emoji entities to be used when rendering the profile. If none, an empty array will be returned.
    /// </summary>
    [JsonPropertyName("emojis")]
    public ImmutableArray<Emoji> Emojis { get; init; }

    /// <summary>
    /// Whether the account has opted into discovery features such as the profile directory.
    /// </summary>
    [JsonPropertyName("discoverable")]
    public bool? Discoverable { get; init; }

    // Statistical attributes

    /// <summary>
    /// The time the account was created
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// When the most recent status was posted.
    /// </summary>
    [JsonPropertyName("last_status_at")]
    public DateTime? LastStatusAt { get; init; }

    /// <summary>
    /// How many statuses are attached to this account.
    /// </summary>
    [JsonPropertyName("statuses_count")]
    public int StatusesCount { get; init; }

    /// <summary>
    /// The reported followers of this profile.
    /// </summary>
    [JsonPropertyName("followers_count")]
    public int FollowersCount { get; init; }

    /// <summary>
    /// The reported follows of this profile.
    /// </summary>
    [JsonPropertyName("following_count")]
    public int FollowingCount { get; init; }

    /// <summary>
    /// Whether the user hides the contents of their follows and followers collections.
    /// </summary>
    [JsonPropertyName("hide_collections")]
    public bool? HideCollections { get; init; }

    /// <summary>
    /// Whether the account wishes to have a “Media” tab with media attachments on their profile.
    /// </summary>
    [JsonPropertyName("show_media")]
    public bool ShowMedia { get; init; }

    /// <summary>
    /// Whether the account wishes to have replies in the “Media” tab on their profile.
    /// </summary>
    [JsonPropertyName("show_media_replies")]
    public bool ShowMediaReplies { get; init; }

    /// <summary>
    /// Whether the account wishes to have a “Featured” tab on their profile.
    /// </summary>
    [JsonPropertyName("show_featured")]
    public bool ShowFeatured { get; init; }

    /// <summary>
    /// Indicates that the profile is currently inactive and that its user has moved to a new account.
    /// </summary>
    [JsonPropertyName("moved")]
    public Account? Moved { get; init; }

    /// <summary>
    /// Additional metadata attached to a profile as name-value pairs.
    /// </summary>
    [JsonPropertyName("fields")]
    public ImmutableArray<Field> Fields { get; init; }

    /// <summary>
    /// A presentational flag. Indicates that the account may perform automated actions, may not be monitored, or identifies as a robot.
    /// </summary>
    [JsonPropertyName("bot")]
    public bool Bot { get; init; }

    /// <summary>
    /// An extra entity to be used with API methods to verify credentials and update credentials.
    /// </summary>
    [JsonPropertyName("source")]
    public Source? Source { get; init; }

    /// <summary>
    /// An extra entity returned when an account is suspended.
    /// </summary>
    [JsonPropertyName("suspended")]
    public bool? Suspended { get; init; }

    /// <summary>
    /// An extra attribute returned only when an account is silenced. If true, indicates that the account should be hidden behind a warning screen.
    /// </summary>
    [JsonPropertyName("limited")]
    public bool? Limited { get; init; }

    /// <summary>
    /// When a timed mute will expire, if applicable.
    /// </summary>
    [JsonPropertyName("mute_expires_at")]
    public DateTime? MuteExpiresAt { get; init; }
}

public sealed record AccountState
{
    /// <summary>
    /// Whether the current account is fully usable.
    /// </summary>
    [JsonPropertyName("functional")]
    public bool Functional { get; init; }

    /// <summary>
    /// Whether the current account has confirmed their email address.
    /// </summary>
    [JsonPropertyName("confirmed")]
    public bool Confirmed { get; init; }

    /// <summary>
    /// Whether the current account has been approved by a moderator.
    /// </summary>
    [JsonPropertyName("approved")]
    public bool Approved { get; init; }

    /// <summary>
    /// Localized string explaining why the account is not functional, if applicable.
    /// </summary>
    [JsonPropertyName("error")]
    public bool Error { get; init; }
    /// <summary>
    /// Reason why the account is not functional, if applicable. Expressed as a code. Additional reasons can be added in the future.
    /// </summary>
    [JsonPropertyName("error_code")]
    public bool ErrorCode { get; init; }
}