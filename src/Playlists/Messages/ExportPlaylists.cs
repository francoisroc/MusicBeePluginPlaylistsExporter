using System.Collections.Generic;

namespace MbPlaylistsExporter.Playlists.Messages;

public record ExportPlaylists(IReadOnlyList<MbPlaylist> Playlists, ExportOptions ExportOptions);