using System.Windows.Forms;

namespace MbPlaylistsExporter.Views;

public static class TreeNodeExtensions
{
    public static bool HasNodes(this TreeNode? node)
        => node != null && node.Nodes != null && node.Nodes.Count > 0;
}