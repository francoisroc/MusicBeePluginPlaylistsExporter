using MbPlaylistsExporter.Logging;
using MbPlaylistsExporter.Messaging;
using MbPlaylistsExporter.Playlists.Messages;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace MbPlaylistsExporter.Playlists.Workers;

public class PlaylistExportWorker
{
    private BackgroundWorker _playlistExportWorker;
    private readonly PlaylistExportService _playlistService;
    private readonly IMessageService _messageService;
    private readonly ILogger _logger;
    private bool _isBusy;
    private IReadOnlyList<MbPlaylist> _playlists;
    private ExportOptions _exportOptions;

    public int PlaylistCount { get; private set; }
    public int CurrentPlaylist { get; private set; }

    public PlaylistExportWorker(PlaylistExportService playlistService, IMessageService messageService, ILogger? logger = null)
    {
        _playlistService = playlistService ?? throw new ArgumentNullException(nameof(playlistService));
        _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
        _logger = logger;
    }

    public void ExportPlaylistAsync(IReadOnlyList<MbPlaylist> playlists, ExportOptions exportOptions)
    {
        if (_isBusy)
            throw new InvalidOperationException("Export is already running");

        _isBusy = true;
        _playlists = playlists ?? throw new ArgumentNullException(nameof(playlists));
        PlaylistCount = _playlists.Count;
        _exportOptions = exportOptions ?? throw new ArgumentNullException(nameof(exportOptions));

        _playlistExportWorker = new BackgroundWorker
        {
            WorkerReportsProgress = true
        };
        _playlistExportWorker.DoWork += ExportSelectedPlaylist;
        _playlistExportWorker.ProgressChanged += UpdateProgress;
        _playlistExportWorker.RunWorkerCompleted += CompleteExport;

        _playlistService.PlaylistFileProcessing += ServicePlaylistFileProcessing;
        _playlistService.PlaylistFileProcessed += ServicePlaylistFileProcessed;

        _playlistExportWorker.RunWorkerAsync();
    }

    private void UpdateProgress(object _, ProgressChangedEventArgs e)
    {
        _messageService.Send(new ExportProgressChanged(e.ProgressPercentage));
    }

    private void CompleteExport(object sender, RunWorkerCompletedEventArgs e)
    {
        _playlistExportWorker.DoWork -= ExportSelectedPlaylist;
        _playlistExportWorker.RunWorkerCompleted -= CompleteExport;
        _playlistExportWorker.ProgressChanged -= UpdateProgress;
        _logger?.LogInfo("Export complete");
        if (e.Error != null)
        {
            _logger?.LogError($"An error occurred: {e.Error}");
        }

        _playlistExportWorker.Dispose();
        _isBusy = false;

        _playlistService.PlaylistFileProcessing -= ServicePlaylistFileProcessing;
        _playlistService.PlaylistFileProcessed -= ServicePlaylistFileProcessed;

        _messageService.Send<ExportComplete>();
    }

    private void ExportSelectedPlaylist(object sender, DoWorkEventArgs e)
    {
        var targetFolder = _exportOptions.TargetFolder;
        var root = _exportOptions.PathTreeRoot;
        var keepRootFolder = _exportOptions.KeepRootFolder;

        if (string.IsNullOrEmpty(targetFolder) || string.IsNullOrEmpty(root))
        {
            _logger.LogError("Missing target folder or path root");
            return;
        }

        CurrentPlaylist = 1;

        foreach (var selectedPlaylist in _playlists)
        {
            _logger?.LogInfo($"Starting copy of playlist {selectedPlaylist.Name} to {targetFolder}");
            try
            {
                var exportOptions = new ExportOptions(targetFolder, root, root, keepRootFolder);
                _playlistService.ExportPlaylistToFolder(selectedPlaylist, exportOptions);
                _logger.LogInfo($"Playlist {selectedPlaylist.Name} exported to {targetFolder}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error during copy process: {ex}");
            }

            try
            {
                _playlistExportWorker.ReportProgress(CurrentPlaylist++ / PlaylistCount);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to update report progress: {ex}");
            }
        }

        _playlistExportWorker.ReportProgress(100);
    }

    private void ServicePlaylistFileProcessing(object _, PlaylistFileProcessEventArgs e)
        => _logger?.LogDebug($"Processing {e.FilePath}");

    private void ServicePlaylistFileProcessed(object sender, PlaylistFileProcessEventArgs e)
        => _logger?.LogDebug($"File processed {e.FilePath}");
}