using System;

namespace MbPlaylistsExporter.Playlists;

/// <summary>
/// MusicBee playlist.
/// </summary>
public record MbPlaylist
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MbPlaylist"/> class.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <param name="name">The name.</param>
    /// <exception cref="System.ArgumentNullException">id</exception>
    public MbPlaylist(string id, string name)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(id));
    }

    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string Name { get; }
}