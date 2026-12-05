using System.Collections.Generic;

namespace MbPlaylistsExporter.Playlists.Messages;

internal record ExportPlaylistsRequest(IReadOnlyList<string> PlaylistNames, ExportOptions ExportOptions);