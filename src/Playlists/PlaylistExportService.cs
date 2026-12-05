using MbPlaylistsExporter.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MbPlaylistsExporter.Playlists;

/// <summary>
/// Playlist service.
/// </summary>
public class PlaylistExportService
{
    /// <summary>
    /// Use UTF8 encoding without byte order mark.
    /// </summary>
    private static readonly Encoding _playlistEncoding = new UTF8Encoding(false);

    /// <summary>
    /// Music Bee API interface.
    /// </summary>
    private readonly MbApiWrapper _mbApi;

    private readonly ILogger? _logger;

    public event EventHandler<PlaylistFileProcessEventArgs> PlaylistFileProcessed;

    public event EventHandler<PlaylistFileProcessEventArgs> PlaylistFileProcessing;

    /// <summary>
    /// Initializes a new instance of the <see cref="PlaylistExportService"/> class.
    /// </summary>
    /// <param name="mbApi">The mb API.</param>
    /// <param name="logger">The logger.</param>
    /// <exception cref="System.ArgumentNullException">mbApi</exception>
    public PlaylistExportService(MbApiWrapper mbApi, ILogger? logger)
    {
        _mbApi = mbApi ?? throw new ArgumentNullException(nameof(mbApi));
        _logger = logger;
    }

    /// <inheritdoc/>
    public IReadOnlyList<MbPlaylist> GetPlaylists() => _mbApi.GetAllPlaylists();

    /// <summary>
    /// Exports a playlist to the specified folder.
    /// </summary>
    /// <param name="playlist">Playlist to export.</param>
    /// <param name="targetFolder">Target folder of the playlist.</param>
    /// <param name="pathTreeRoot">Root of the music file path to use path from.</param>
    /// <param name="targetSubFolder">Sub folder for the music files.</param>
    public void ExportPlaylistToFolder(MbPlaylist playlist, ExportOptions exportOptions)
    {
        string[] playlistFiles;

        var success = _mbApi.TryGetPlaylistTracks(playlist, out playlistFiles);
        if (!success)
        {
            _logger?.LogError($"Failed to retrieve files from the playlist {playlist.Name}");
            return;
        }

        var playlistName = playlist.GetNameWithoutFolder();

        var playlistFile = new FileInfo(Path.Combine(exportOptions.TargetFolder, $"{playlistName}.m3u8"));

        if (!Directory.Exists(exportOptions.TargetFolder))
        {
            _logger?.LogError($"Creating target folder {exportOptions.TargetFolder}");
            Directory.CreateDirectory(exportOptions.TargetFolder);
        }

        _logger?.LogInfo($"Start processing playlist {playlistFile}");
        var stream = playlistFile.Open(FileMode.Create, FileAccess.Write, FileShare.Write);
        using var writer = new StreamWriter(stream, _playlistEncoding);

        var subFolder = exportOptions.KeepRootFolder ? exportOptions.TargetSubFolder : string.Empty;

        foreach (var track in playlistFiles)
        {
            _logger?.LogDebug($"Start processing file {track}");
            RaiseProcessingPlaylistFile(playlist.Id, track);
            var index = track.IndexOf(exportOptions.PathTreeRoot) + 1;

            if (index > 0)
            {
                index = track.IndexOf('\\', index) + 1;

                if (index > 0)
                {
                    string sourceSubPath = track.Substring(index);
                    string targetFile = Path.Combine(exportOptions.TargetFolder, subFolder, sourceSubPath);

                    var targetDir = Path.GetDirectoryName(targetFile);
                    if (!Directory.Exists(targetDir))
                    {
                        Directory.CreateDirectory(targetDir);
                    }

                    var sourceTrack = new FileInfo(track);
                    var targetTrack = new FileInfo(targetFile);

                    // Overwrite only if file is different
                    if (!targetTrack.Exists
                        || sourceTrack.Length != targetTrack.Length
                        || sourceTrack.LastWriteTimeUtc != targetTrack.LastWriteTimeUtc)
                    {
                        File.Copy(track, targetFile, true);
                    }

                    writer.WriteLine($"{(string.IsNullOrEmpty(subFolder) ? string.Empty : subFolder + '/')}{sourceSubPath.Replace('\\', '/')}");

                    _logger?.LogDebug($"File copied to {targetFile}");

                    RaiseProcessedPlaylistFile(playlist.Id, targetFile);
                }
                else
                {
                    _logger?.LogError($"Source subpath not found.");
                }
            }
            else
            {
                _logger?.LogError($"Source path root not found: {exportOptions.PathTreeRoot} in {track}");
            }
        }

        writer.Flush();

        _logger?.LogInfo("Playlist export complete.");
    }

    /// <inheritdoc/>
    private void RaiseProcessingPlaylistFile(string id, string sourceFilePath)
    {
        PlaylistFileProcessing?.Invoke(this, new PlaylistFileProcessEventArgs(id, sourceFilePath));
    }

    /// <inheritdoc/>
    private void RaiseProcessedPlaylistFile(string id, string targetFilePath)
    {
        PlaylistFileProcessed?.Invoke(this, new PlaylistFileProcessEventArgs(id, targetFilePath));
    }
}