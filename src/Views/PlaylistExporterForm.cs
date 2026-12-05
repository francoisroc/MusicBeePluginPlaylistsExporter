using MbPlaylistsExporter.Logging;
using MbPlaylistsExporter.Messaging;
using MbPlaylistsExporter.Playlists;
using MbPlaylistsExporter.Playlists.Messages;
using MbPlaylistsExporter.Settings;
using MusicBeePlugin;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MbPlaylistsExporter.Views;

public partial class PlaylistExporterForm : Form
{
    private readonly StringBuilder _logBuilder = new(10000);
    private readonly MbApiWrapper _mbApiWrapper;
    private readonly IMessageService _messageService;

    /// <summary>
    /// Initializes a new instance of the <see cref="PlaylistExporterForm"/> class.
    /// </summary>
    public PlaylistExporterForm(MbApiWrapper mbApiWrapper, IMessageService messageService)
    {
        _mbApiWrapper = mbApiWrapper;
        _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));

        InitializeComponent();

        tvPlaylists.AfterCheck += CheckSubPlaylistsRecursively;

        _messageService.Register<LogMessage>(HandleLogMessage);
        _messageService.Register<PlaylistsRefreshed>(UpdatePlaylistPanel);
        _messageService.Register<ExportProgressChanged>(UpdateProgress);
        _messageService.Register<ExportComplete>(HandleExportComplete);
    }

    private void HandleExportComplete(ExportComplete complete)
    {
        EnableInputs(true);
    }

    private void PlaylistExporterForm_Load(object sender, EventArgs e)
    {
        SkinControls();

        LoadPlaylists();
    }

    private void UpdatePlaylistPanel(PlaylistsRefreshed refreshMessage)
    {
        lblLoading.Visible = false;

        if (refreshMessage?.Playlists == null)
            return;

        tvPlaylists.BeginUpdate();

        tvPlaylists.Nodes.Clear();

        foreach (var item in refreshMessage.Playlists)
        {
            var parts = item.Name.Split('\\');
            var currentNodes = tvPlaylists.Nodes;
            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];

                if (i == parts.Length - 1)
                {
                    // Last item
                    var treeNode = new TreeNode
                    {
                        Text = part,
                        Name = item.Name
                    };

                    currentNodes.Add(treeNode);
                }
                else
                {
                    var candidates = currentNodes.Find(part, false);
                    if (candidates.Length > 0)
                    {
                        currentNodes = candidates[0].Nodes;
                    }
                    else
                    {
                        var treeNode = new TreeNode
                        {
                            Text = part,
                            Name = part
                        };

                        currentNodes.Add(treeNode);
                        currentNodes = treeNode.Nodes;
                    }
                }
            }
        }

        tvPlaylists.EndUpdate();
    }

    /// <summary>
    /// Sets the settings.
    /// </summary>
    /// <param name="settings">The settings.</param>
    public void SetSettings(PlaylistExporterSettings settings)
    {
        tbRoot.Text = settings.Root;
        tbTargetFolder.Text = settings.TargetFolder;
        cbKeepRootFolderForExport.Checked = settings.KeepRootFolderForExport;
    }

    /// <summary>
    /// Gets the settings.
    /// </summary>
    /// <returns>An instance of <see cref="PlaylistExporterSettings"/>.</returns>
    public PlaylistExporterSettings GetSettings()
    {
        var settings = new PlaylistExporterSettings
        {
            Root = tbRoot.Text,
            TargetFolder = tbTargetFolder.Text,
            KeepRootFolderForExport = cbKeepRootFolderForExport.Checked
        };

        return settings;
    }

    /// <summary>
    /// Handles the log message.
    /// </summary>
    /// <param name="log">The log.</param>
    private void HandleLogMessage(LogMessage log)
    {
        LogLine(log.Message);
    }

    private void CheckSubPlaylistsRecursively(object sender, TreeViewEventArgs e)
    {
        if (e.Node.HasNodes())
        {
            e.Node.Nodes.CheckRecursively(e.Node.Checked);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        try
        {
            tvPlaylists.AfterCheck -= CheckSubPlaylistsRecursively;
        }
        catch
        {
            // Do not prevent form closing
        }
        finally
        {
            base.OnFormClosing(e);
        }
    }

    //private void UpdatePlaylistPanel()
    //{
    //    tvPlaylists.BeginUpdate();

    //    tvPlaylists.Nodes.Clear();

    //    foreach (var item in _playlists)
    //    {
    //        var parts = item.Name.Split('\\');
    //        var currentNodes = tvPlaylists.Nodes;
    //        for (int i = 0; i < parts.Length; i++)
    //        {
    //            var part = parts[i];

    //            if (i == parts.Length - 1)
    //            {
    //                // Last item
    //                var treeNode = new TreeNode
    //                {
    //                    Text = part,
    //                    Name = item.Name
    //                };

    //                currentNodes.Add(treeNode);
    //            }
    //            else
    //            {
    //                var candidates = currentNodes.Find(part, false);
    //                if (candidates.Length > 0)
    //                {
    //                    currentNodes = candidates[0].Nodes;
    //                }
    //                else
    //                {
    //                    var treeNode = new TreeNode
    //                    {
    //                        Text = part,
    //                        Name = part
    //                    };

    //                    currentNodes.Add(treeNode);
    //                    currentNodes = treeNode.Nodes;
    //                }
    //            }
    //        }
    //    }

    //    tvPlaylists.EndUpdate();
    //}

    //public void LoadPlaylist(object sender, DoWorkEventArgs e)
    //{
    //    _playlists = _playlistService.GetPlaylists();

    //    Invoke(UpdatePlaylistPanel);
    //}

    //private void HideLoadingLabel(object _, RunWorkerCompletedEventArgs _)
    //    => lblLoading.Visible = false;

    //private void InitializeWorkers()
    //{
    //    _playlistLoadingWorker.DoWork += LoadPlaylist;
    //    _playlistLoadingWorker.RunWorkerCompleted += HideLoadingLabel;
    //}

    private void SkinControls()
    {
        var apiInterface = _mbApiWrapper.ApiInterface;

        var panelBackColor = Color.FromArgb(
            apiInterface.Setting_GetSkinElementColour(
                Plugin.SkinElement.SkinInputPanel,
                Plugin.ElementState.ElementStateDefault,
                Plugin.ElementComponent.ComponentBackground));
        var panelForeColor = Color.FromArgb(
            apiInterface.Setting_GetSkinElementColour(
                Plugin.SkinElement.SkinInputPanel,
                Plugin.ElementState.ElementStateDefault,
                Plugin.ElementComponent.ComponentForeground));

        var inputBackColor = Color.FromArgb(
            apiInterface.Setting_GetSkinElementColour(
                Plugin.SkinElement.SkinInputControl,
                Plugin.ElementState.ElementStateDefault,
                Plugin.ElementComponent.ComponentBackground));

        var inputForeColor = Color.FromArgb(
            apiInterface.Setting_GetSkinElementColour(
                Plugin.SkinElement.SkinInputControl,
                Plugin.ElementState.ElementStateDefault,
                Plugin.ElementComponent.ComponentForeground));

        var inputBorderColor = Color.FromArgb(
            apiInterface.Setting_GetSkinElementColour(
                Plugin.SkinElement.SkinInputControl,
                Plugin.ElementState.ElementStateDefault,
                Plugin.ElementComponent.ComponentBorder));

        BackColor = panelBackColor;
        ForeColor = panelForeColor;

        foreach (Control control in Controls)
        {
            if (control is Button btn)
            {
                btn.BackColor = inputBackColor;
                btn.ForeColor = inputForeColor;

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = inputBorderColor;
            }
            else if (control is ComboBox combo)
            {
                combo.BackColor = inputBackColor;
                combo.ForeColor = inputForeColor;

                combo.FlatStyle = FlatStyle.Flat;
            }
            else if (control is DataGridView dgv)
            {
                dgv.BackColor = inputBackColor;
                dgv.ForeColor = inputForeColor;

                dgv.BackgroundColor = control.BackColor;
                dgv.DefaultCellStyle.BackColor = control.BackColor;
            }
            else if (control is TextBox || control is ListBox || control is TreeView)
            {
                control.BackColor = inputBackColor;
                control.ForeColor = inputForeColor;
            }
            else
            {
                control.BackColor = panelBackColor;
                control.ForeColor = panelForeColor;
            }
        }
    }

    private void RefreshPlaylistClick(object sender, EventArgs e)
    {
        LoadPlaylists();
    }

    private void LoadPlaylists()
    {
        lblLoading.Visible = true;
        _messageService.Send<RefreshPlaylists>();
    }

    private void EnableInputs(bool enabled)
    {
        tbTargetFolder.Enabled = enabled;
        tbRoot.Enabled = enabled;
        //tbSubFolder.Enabled = enabled;
        btExport.Enabled = enabled;
        cbKeepRootFolderForExport.Enabled = enabled;
    }

    private void ExportPlaylistClick(object sender, EventArgs e)
    {
        EnableInputs(false);
        var checkedNodes = new List<TreeNode>();
        tvPlaylists.Nodes.FindCheckedNodes(checkedNodes);

        if (checkedNodes.Any())
        {
            LogLine("Starting playlist copy");
            var playlistNames = checkedNodes.Select(t => t.Name).ToList();
            ExportOptions exportOptions = new(
                tbTargetFolder.Text,
                tbRoot.Text,
                tbRoot.Text,
                cbKeepRootFolderForExport.Checked
                );

            var exportPlaylists = new ExportPlaylistsRequest(playlistNames, exportOptions);
            _messageService.Send(exportPlaylists);
            progressBar1.Value = 0;
        }
        else
        {
            LogLine("No playlist selected");
            EnableInputs(true);
        }
    }

    private void UpdateProgress(ExportProgressChanged e)
    {
        progressBar1.Value = e.ProgressPercentage;
    }

    //private void CompleteExport(object sender, RunWorkerCompletedEventArgs e)
    //{
    //    _playlistExportWorker.DoWork -= ExportSelectedPlaylist;
    //    _playlistExportWorker.RunWorkerCompleted -= CompleteExport;
    //    _playlistExportWorker.ProgressChanged -= UpdateProgress;
    //    LogLine("Export complete");
    //    if (e.Error != null)
    //    {
    //        LogLine($"{e.Error}");
    //    }
    //    EnableInputs(true);
    //    _playlistExportWorker.Dispose();
    //}

    //private void ExportSelectedPlaylist(object sender, DoWorkEventArgs e)
    //{
    //    var targetFolder = tbTargetFolder.Text;
    //    var root = tbRoot.Text;
    //    if (!string.IsNullOrEmpty(targetFolder) && !string.IsNullOrEmpty(root))
    //    {
    //        UpdateSettings(targetFolder, root);

    //        _allPlaylistsFilesCount = 0; // _selectedPlaylists.Sum(p => p.Tracks.Count);
    //        _exportPlaylistCount = _selectedPlaylists.Count;
    //        _counter = 0;

    //        foreach (var selectedPlaylist in _selectedPlaylists)
    //        {
    //            LogLine($"Starting copy of playlist {selectedPlaylist.Name} to {targetFolder}");
    //            try
    //            {
    //                var exportOptions = new Model.ExportOptions(targetFolder, root, root, cbKeepRootFolderForExport.Checked);
    //                _playlistService.ExportPlaylistToFolder(selectedPlaylist, exportOptions);
    //                _counter++;
    //                LogLine($"Playlist {selectedPlaylist.Name} exported to {targetFolder}");
    //            }
    //            catch (Exception ex)
    //            {
    //                LogLine($"Error during copy process: {ex}");
    //            }

    //            // _playlistExportWorker.ReportProgress(_counter++ * 100 / count);
    //        }

    //        _playlistExportWorker.ReportProgress(100);
    //    }
    //    else
    //    {
    //        LogLine("Target folder empty");
    //    }
    //}

    private void LogLine(string message)
    {
        Invoke(new Action(() =>
        {
            _logBuilder.AppendLine(message);
            tbLog.Text = _logBuilder.ToString();
            tbLog.SelectionStart = tbLog.Text.Length;
            tbLog.ScrollToCaret();
        }));
    }

    //private string GetSettingsPath()
    //{
    //    string dataPath = _mbApiInterface.Setting_GetPersistentStoragePath();
    //    return Path.Combine(dataPath, "PlaylistExporter", "settings.json");
    //}

    //private void LoadSettings()
    //{
    //    var path = GetSettingsPath();

    //    try
    //    {
    //        if (File.Exists(path))
    //        {
    //            var settingsRaw = File.ReadAllText(path);
    //            _settings = JsonConvert.DeserializeObject<Settings>(settingsRaw);
    //        }
    //    }
    //    finally
    //    {
    //        if (_settings == null)
    //        {
    //            _settings = new Settings
    //            {
    //                Root = "Artistes",
    //                TargetFolder = "d:\\temp"
    //            };
    //        }
    //    }
    //}

    //private void UpdateSettings(string targetFolder, string root)
    //{
    //    bool mustSave = false;
    //    if (_settings.TargetFolder != targetFolder)
    //    {
    //        _settings.TargetFolder = targetFolder;
    //        mustSave = true;
    //    }

    //    if (_settings.Root != root)
    //    {
    //        _settings.Root = root;
    //        mustSave = true;
    //    }

    //    if (mustSave)
    //    {
    //        var settingsRaw = JsonConvert.SerializeObject(
    //            _settings, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() });

    //        var path = GetSettingsPath();
    //        var directory = Path.GetDirectoryName(path);

    //        if (!Directory.Exists(directory))
    //        {
    //            Directory.CreateDirectory(directory);
    //        }

    //        File.WriteAllText(path, settingsRaw);
    //    }
    //}
}