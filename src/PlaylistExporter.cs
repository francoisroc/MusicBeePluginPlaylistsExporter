using MbPlaylistsExporter.Logging;
using MbPlaylistsExporter.Messaging;
using MbPlaylistsExporter.Playlists;
using MbPlaylistsExporter.Playlists.Messages;
using MbPlaylistsExporter.Playlists.Workers;
using MbPlaylistsExporter.Settings;
using MbPlaylistsExporter.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MbPlaylistsExporter;

public class PlaylistExporter
{
    private readonly MbApiWrapper _mbApiWrapper;
    private readonly IMessageService _messageService;
    private readonly MessageLogger _logger;
    private readonly SettingsService _settingsService;

    private PlaylistExportWorker _playlistExportWorker;

    public PlaylistExporter(MbApiWrapper mbApiWrapper)
    {
        _mbApiWrapper = mbApiWrapper ?? throw new ArgumentNullException(nameof(mbApiWrapper));
        _messageService = new MessageService();
        _logger = new MessageLogger(_messageService);
        _settingsService = new SettingsService(mbApiWrapper.GetPersistentStorage());

        RegisterMessageHandlers();
    }

    private void RegisterMessageHandlers()
    {
        _messageService.Register<RefreshPlaylists>(GetPlaylists);
        _messageService.Register<ExportPlaylistsRequest>(FilterAndExportPlaylists);
    }

    private void FilterAndExportPlaylists(ExportPlaylistsRequest request)
    {
        var names = request.PlaylistNames.ToHashSet();
        var playlists = _mbApiWrapper.GetAllPlaylists().Where(p => names.Contains(p.Name)).ToList();

        if (playlists.Count == 0)
        {
            _logger?.LogInfo($"No playlists found matching the names: {string.Join(", ", names)}");
            return;
        }

        _logger?.LogInfo($"{playlists.Count} playlist(s) to export");

        ExportPlaylists(playlists, request.ExportOptions);
    }

    private void ExportPlaylists(List<MbPlaylist> playlists, ExportOptions exportOptions)
    {
        var playlistService = new PlaylistExportService(_mbApiWrapper, _logger);
        _playlistExportWorker = new PlaylistExportWorker(playlistService, _messageService, _logger);
        _playlistExportWorker.ExportPlaylistAsync(playlists, exportOptions);

        var newSettings = new PlaylistExporterSettings
        {
            KeepRootFolderForExport = exportOptions.KeepRootFolder,
            Root = exportOptions.PathTreeRoot,
            TargetFolder = exportOptions.TargetFolder
        };

        _settingsService.SaveSettings(newSettings);
    }

    private void GetPlaylists(RefreshPlaylists _)
    {
        var playlists = _mbApiWrapper.GetAllPlaylists();
        _messageService.Send(new PlaylistsRefreshed { Playlists = playlists });
    }

    public void Start()
    {
        var settings = _settingsService.LoadSettings();

        var form = new PlaylistExporterForm(_mbApiWrapper, _messageService);
        form.SetSettings(settings);
        form.Show();
    }
}