using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;

namespace MbPlaylistsExporter.Settings;

public class SettingsService
{
    private static readonly Encoding _encoding = new UTF8Encoding(false);

    private static readonly PlaylistExporterSettings DefaultSettings = new()
    {
        Root = "Artistes",
        TargetFolder = @"d:\temp",
        KeepRootFolderForExport = true
    };

    private readonly FileInfo _targetSettingsFile;

    private PlaylistExporterSettings _settings;

    public SettingsService(string targetFolder)
    {
        if (targetFolder == null)
            throw new ArgumentNullException(nameof(targetFolder));

        _targetSettingsFile = new FileInfo(Path.Combine(targetFolder, "PlaylistExporter", "settings.json"));
    }

    public PlaylistExporterSettings LoadSettings()
    {
        try
        {
            if (_targetSettingsFile.Exists)
            {
                using var reader = new StreamReader(_targetSettingsFile.OpenRead(), _encoding);
                var settingsRaw = reader.ReadToEnd();
                _settings = JsonConvert.DeserializeObject<PlaylistExporterSettings>(settingsRaw);
            }
        }
        finally
        {
            _settings ??= DefaultSettings;
        }

        return _settings;
    }

    public void SaveSettings(PlaylistExporterSettings settings)
    {
        using var writer = new StreamWriter(_targetSettingsFile.OpenWrite(), _encoding);
        writer.WriteLine(JsonConvert.SerializeObject(settings));
        writer.Flush();
    }
}