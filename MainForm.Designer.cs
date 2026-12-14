namespace SnippetTool;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        toolStrip = new ToolStrip();
        newButton = new ToolStripButton();
        backButton = new ToolStripButton();
        forwardButton = new ToolStripButton();
        copyButton = new ToolStripButton();
        deleteButton = new ToolStripButton();
        folderButton = new ToolStripButton();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        pictureBox = new PictureBox();
        toolStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
        SuspendLayout();

        toolStrip.Items.AddRange(new ToolStripItem[] { newButton, backButton, forwardButton, copyButton, deleteButton, folderButton });
        toolStrip.Name = "toolStrip";

        newButton.Text = "New snip (Ctrl+N)";
        newButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        newButton.Click += NewSnip_Click;

        backButton.Text = "\u25C0 Back";
        backButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        backButton.ToolTipText = "Previous screenshot (Left arrow)";
        backButton.Click += Back_Click;

        forwardButton.Text = "Forward \u25B6";
        forwardButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        forwardButton.ToolTipText = "Next screenshot (Right arrow)";
        forwardButton.Click += Forward_Click;

        copyButton.Text = "Copy";
        copyButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        copyButton.Click += Copy_Click;

        deleteButton.Text = "Delete";
        deleteButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        deleteButton.Click += Delete_Click;

        folderButton.Text = "Open folder";
        folderButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        folderButton.Click += OpenFolder_Click;

        statusStrip.Items.Add(statusLabel);
        statusStrip.Name = "statusStrip";

        pictureBox.Dock = DockStyle.Fill;
        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox.BackColor = Color.FromArgb(32, 32, 32);
        pictureBox.Name = "pictureBox";
        pictureBox.TabStop = false;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 600);
        Controls.Add(pictureBox);
        Controls.Add(statusStrip);
        Controls.Add(toolStrip);
        Text = "Snippet Tool";
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ToolStrip toolStrip;
    private ToolStripButton newButton;
    private ToolStripButton backButton;
    private ToolStripButton forwardButton;
    private ToolStripButton copyButton;
    private ToolStripButton deleteButton;
    private ToolStripButton folderButton;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private PictureBox pictureBox;
}
