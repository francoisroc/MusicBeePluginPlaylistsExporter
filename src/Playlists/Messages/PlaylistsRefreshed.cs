using System.Collections.Generic;

namespace MbPlaylistsExporter.Playlists.Messages;

public class PlaylistsRefreshed
{
    public IReadOnlyList<MbPlaylist> Playlists { get; init; }
}