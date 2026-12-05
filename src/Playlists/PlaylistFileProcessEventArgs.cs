using System;

namespace MbPlaylistsExporter.Playlists;

/// <summary>
/// Playlist file processed event args.
/// </summary>
/// <seealso cref="System.EventArgs" />
public class PlaylistFileProcessEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlaylistFileProcessEventArgs"/> class.
    /// </summary>
    /// <param name="playlistId">The playlist identifier.</param>
    /// <param name="filePath">The file path.</param>
    /// <exception cref="System.ArgumentNullException">
    /// playlistId
    /// or
    /// filePath
    /// </exception>
    public PlaylistFileProcessEventArgs(string playlistId, string filePath)
    {
        PlaylistId = playlistId ?? throw new ArgumentNullException(nameof(playlistId));
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    }

    /// <summary>
    /// Gets the playlist identifier.
    /// </summary>
    public string PlaylistId { get; }

    /// <summary>
    /// Gets the file path.
    /// </summary>
    public string FilePath { get; }
}