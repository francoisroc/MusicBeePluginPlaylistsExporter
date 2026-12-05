using MbPlaylistsExporter.Logging;
using MbPlaylistsExporter.Playlists;
using System;
using System.Collections.Generic;
using static MusicBeePlugin.Plugin;

namespace MbPlaylistsExporter;

/// <summary>
/// MusicBee API wrapper.
/// </summary>
public class MbApiWrapper
{
    private readonly MusicBeeApiInterface _mbApiInterface;
    private readonly ILogger? _logger;

    public MusicBeeApiInterface ApiInterface => _mbApiInterface;

    /// <summary>
    /// Initializes a new instance of the <see cref="MbApiWrapper"/> class.
    /// </summary>
    /// <param name="mbApiInterface">The mb API interface.</param>
    /// <param name="logger">The logger.</param>
    public MbApiWrapper(ref MusicBeeApiInterface mbApiInterface, ILogger? logger = null)
    {
        _mbApiInterface = mbApiInterface;
        _logger = logger;
    }

    /// <summary>
    /// Gets all playlists.
    /// </summary>
    /// <returns>A list of <see cref="MbPlaylist"/>.</returns>
    public IReadOnlyList<MbPlaylist> GetAllPlaylists()
    {
        _mbApiInterface.Playlist_QueryPlaylists();

        var mbPlaylists = new List<MbPlaylist>();

        string playlist = _mbApiInterface.Playlist_QueryGetNextPlaylist();
        while (playlist != null)
        {
            string playlistName = _mbApiInterface.Playlist_GetName(playlist);
            var mbPlaylist = new MbPlaylist(playlist, playlistName);
            mbPlaylists.Add(mbPlaylist);

            // Query the next mbPlaylist to start again
            playlist = _mbApiInterface.Playlist_QueryGetNextPlaylist();
        }

        return mbPlaylists;
    }

    /// <summary>
    /// Tries the get playlist tracks.
    /// </summary>
    /// <param name="playlist">The playlist.</param>
    /// <param name="tracks">The tracks.</param>
    /// <returns>true if the query succeeded; otherwise false.</returns>
    public bool TryGetPlaylistTracks(MbPlaylist playlist, out string[]? tracks)
    {
        if (playlist == null)
            throw new ArgumentNullException(nameof(playlist));

        string[] playlistFiles = [];
        var success = _mbApiInterface.Playlist_QueryFiles(playlist.Id)
            && _mbApiInterface.Playlist_QueryFilesEx(playlist.Id, out playlistFiles);

        if (success)
        {
            tracks = playlistFiles;
            return true;
        }

        tracks = null;
        _logger?.LogError($"Failed to retrieve files from the playlist {playlist.Name}");
        return false;
    }

    public string GetPersistentStorage()
        => _mbApiInterface.Setting_GetPersistentStoragePath();
}