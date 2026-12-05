using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MbPlaylistsExporter.Views;

public static class TreeNodeCollectionExtensions
{
    extension(TreeNodeCollection? collection)
    {
        public void CheckRecursively(bool check)
        {
            if (collection == null)
                return;

            foreach (TreeNode node in collection)
            {
                node.Checked = check;
                if (node.HasNodes())
                {
                    CheckRecursively(node.Nodes, check);
                }
            }
        }

        public void FindCheckedNodes(List<TreeNode> checkedNodes)
        {
            if (checkedNodes == null)
                throw new ArgumentNullException(nameof(checkedNodes));

            if (collection == null)
            {
                return;
            }

            foreach (TreeNode node in collection)
            {
                if (node.Checked)
                {
                    checkedNodes.Add(node);
                }

                FindCheckedNodes(node.Nodes, checkedNodes);
            }
        }
    }
}