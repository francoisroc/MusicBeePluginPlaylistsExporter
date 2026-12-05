namespace MbPlaylistsExporter.Playlists;

public static class MbPlaylistExtensions
{
    extension(MbPlaylist playlist)
    {
        public string GetNameWithoutFolder()
        {
            var separatorIndex = playlist.Name.LastIndexOf('\\');
            var playlistName = separatorIndex >= 0 ? playlist.Name.Substring(separatorIndex + 1) : playlist.Name;
            return playlistName;
        }
    }
}