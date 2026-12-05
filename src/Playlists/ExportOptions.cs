namespace MbPlaylistsExporter.Playlists;

/// <summary>
/// Playlist export options.
/// </summary>
/// <seealso cref="System.IEquatable&lt;MusicBeePlugin.Model.ExportOptions&gt;" />
/// <param name="TargetFolder">Gets or sets the target folder.</param>
/// <param name="PathTreeRoot">Gets or sets the name of the tree root in path to export.</param>
/// <param name="TargetSubFolder">Gets or sets target subfolder.</param>
/// <param name="KeepRootFolder">
/// Gets or sets a value indicating whether the <see cref="PathTreeRoot"/> name is kept in the target folder.</param>
public record ExportOptions(string TargetFolder, string PathTreeRoot, string TargetSubFolder, bool KeepRootFolder);