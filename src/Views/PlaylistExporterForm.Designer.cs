
namespace MbPlaylistsExporter.Views;

partial class PlaylistExporterForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.btnRefresh = new System.Windows.Forms.Button();
        this.tbRoot = new System.Windows.Forms.TextBox();
        this.label1 = new System.Windows.Forms.Label();
        this.btExport = new System.Windows.Forms.Button();
        this.lblLoading = new System.Windows.Forms.Label();
        this.label3 = new System.Windows.Forms.Label();
        this.tbTargetFolder = new System.Windows.Forms.TextBox();
        this.lblResult = new System.Windows.Forms.Label();
        this.tvPlaylists = new System.Windows.Forms.TreeView();
        this.tbLog = new System.Windows.Forms.TextBox();
        this.progressBar1 = new System.Windows.Forms.ProgressBar();
        this.cbKeepRootFolderForExport = new System.Windows.Forms.CheckBox();
        this.SuspendLayout();
        // 
        // btnRefresh
        // 
        this.btnRefresh.Location = new System.Drawing.Point(8, 10);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(123, 23);
        this.btnRefresh.TabIndex = 1;
        this.btnRefresh.Text = "Refresh playlists";
        this.btnRefresh.UseVisualStyleBackColor = true;
        this.btnRefresh.Click += new System.EventHandler(this.RefreshPlaylistClick);
        // 
        // tbRoot
        // 
        this.tbRoot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.tbRoot.Location = new System.Drawing.Point(153, 496);
        this.tbRoot.Name = "tbRoot";
        this.tbRoot.Size = new System.Drawing.Size(145, 20);
        this.tbRoot.TabIndex = 2;
        this.tbRoot.Text = "Artistes";
        // 
        // label1
        // 
        this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(12, 499);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(135, 13);
        this.label1.TabIndex = 4;
        this.label1.Text = "Source structure root folder";
        // 
        // btExport
        // 
        this.btExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btExport.Location = new System.Drawing.Point(304, 496);
        this.btExport.Name = "btExport";
        this.btExport.Size = new System.Drawing.Size(144, 46);
        this.btExport.TabIndex = 6;
        this.btExport.Text = "Export";
        this.btExport.UseVisualStyleBackColor = true;
        this.btExport.Click += new System.EventHandler(this.ExportPlaylistClick);
        // 
        // lblLoading
        // 
        this.lblLoading.AutoSize = true;
        this.lblLoading.Location = new System.Drawing.Point(150, 15);
        this.lblLoading.Name = "lblLoading";
        this.lblLoading.Size = new System.Drawing.Size(89, 13);
        this.lblLoading.TabIndex = 7;
        this.lblLoading.Text = "loading playlists...";
        this.lblLoading.Visible = false;
        // 
        // label3
        // 
        this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.label3.AutoSize = true;
        this.label3.Location = new System.Drawing.Point(12, 473);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(67, 13);
        this.label3.TabIndex = 8;
        this.label3.Text = "Target folder";
        // 
        // tbTargetFolder
        // 
        this.tbTargetFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.tbTargetFolder.Location = new System.Drawing.Point(153, 470);
        this.tbTargetFolder.Name = "tbTargetFolder";
        this.tbTargetFolder.Size = new System.Drawing.Size(295, 20);
        this.tbTargetFolder.TabIndex = 9;
        this.tbTargetFolder.Text = "D:\\temp";
        // 
        // lblResult
        // 
        this.lblResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblResult.AutoSize = true;
        this.lblResult.Location = new System.Drawing.Point(15, 685);
        this.lblResult.Name = "lblResult";
        this.lblResult.Size = new System.Drawing.Size(0, 13);
        this.lblResult.TabIndex = 10;
        // 
        // tvPlaylists
        // 
        this.tvPlaylists.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.tvPlaylists.CheckBoxes = true;
        this.tvPlaylists.Location = new System.Drawing.Point(8, 39);
        this.tvPlaylists.Name = "tvPlaylists";
        this.tvPlaylists.Size = new System.Drawing.Size(440, 425);
        this.tvPlaylists.TabIndex = 11;
        // 
        // tbLog
        // 
        this.tbLog.AcceptsReturn = true;
        this.tbLog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.tbLog.CausesValidation = false;
        this.tbLog.Location = new System.Drawing.Point(8, 548);
        this.tbLog.Multiline = true;
        this.tbLog.Name = "tbLog";
        this.tbLog.ReadOnly = true;
        this.tbLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.tbLog.Size = new System.Drawing.Size(440, 112);
        this.tbLog.TabIndex = 12;
        // 
        // progressBar1
        // 
        this.progressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this.progressBar1.Location = new System.Drawing.Point(8, 674);
        this.progressBar1.Name = "progressBar1";
        this.progressBar1.Size = new System.Drawing.Size(440, 23);
        this.progressBar1.TabIndex = 13;
        // 
        // cbKeepRootFolderForExport
        // 
        this.cbKeepRootFolderForExport.AutoSize = true;
        this.cbKeepRootFolderForExport.Checked = true;
        this.cbKeepRootFolderForExport.CheckState = System.Windows.Forms.CheckState.Checked;
        this.cbKeepRootFolderForExport.Location = new System.Drawing.Point(153, 523);
        this.cbKeepRootFolderForExport.Name = "cbKeepRootFolderForExport";
        this.cbKeepRootFolderForExport.Size = new System.Drawing.Size(148, 17);
        this.cbKeepRootFolderForExport.TabIndex = 14;
        this.cbKeepRootFolderForExport.Text = "Keep root folder for export";
        this.cbKeepRootFolderForExport.UseVisualStyleBackColor = true;
        // 
        // PlaylistExporterForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(460, 710);
        this.Controls.Add(this.cbKeepRootFolderForExport);
        this.Controls.Add(this.progressBar1);
        this.Controls.Add(this.tbLog);
        this.Controls.Add(this.tvPlaylists);
        this.Controls.Add(this.lblResult);
        this.Controls.Add(this.tbTargetFolder);
        this.Controls.Add(this.label3);
        this.Controls.Add(this.lblLoading);
        this.Controls.Add(this.btExport);
        this.Controls.Add(this.label1);
        this.Controls.Add(this.tbRoot);
        this.Controls.Add(this.btnRefresh);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
        this.Name = "PlaylistExporterForm";
        this.Text = "Playlist Exporter";
        this.Load += new System.EventHandler(this.PlaylistExporterForm_Load);
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.TextBox tbRoot;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Button btExport;
    private System.Windows.Forms.Label lblLoading;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox tbTargetFolder;
    private System.Windows.Forms.Label lblResult;
    private System.Windows.Forms.TreeView tvPlaylists;
    private System.Windows.Forms.TextBox tbLog;
    private System.Windows.Forms.ProgressBar progressBar1;
    private System.Windows.Forms.CheckBox cbKeepRootFolderForExport;
}
