namespace MbPlaylistsExporter.Playlists.Messages;

public readonly struct ExportProgressChanged(int progressPercentage)
{
    public int ProgressPercentage { get; } = progressPercentage;
}