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
        autoClipboardButton = new ToolStripButton();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        pictureBox = new PictureBox();
        welcomeLayout = new TableLayoutPanel();
        welcomeTitle = new Label();
        welcomeSubtitle = new Label();
        welcomeSteps = new Label();
        welcomeNewSnipButton = new Button();
        welcomeHint = new Label();
        toolStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
        welcomeLayout.SuspendLayout();
        SuspendLayout();

        toolStrip.Items.AddRange(new ToolStripItem[] { newButton, backButton, forwardButton, copyButton, deleteButton, folderButton, autoClipboardButton });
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

        autoClipboardButton.Text = "Auto-clipboard";
        autoClipboardButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        autoClipboardButton.CheckOnClick = true;
        autoClipboardButton.ToolTipText = "Copy each new snip to the clipboard automatically";
        autoClipboardButton.Click += AutoClipboard_Click;

        statusStrip.Items.Add(statusLabel);
        statusStrip.Name = "statusStrip";

        pictureBox.Dock = DockStyle.Fill;
        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox.BackColor = Color.FromArgb(32, 32, 32);
        pictureBox.Name = "pictureBox";
        pictureBox.TabStop = false;

        welcomeTitle.Anchor = AnchorStyles.None;
        welcomeTitle.AutoSize = true;
        welcomeTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
        welcomeTitle.ForeColor = Color.FromArgb(32, 32, 32);
        welcomeTitle.Name = "welcomeTitle";
        welcomeTitle.Text = "Welcome to Snippet Tool";
        welcomeTitle.TextAlign = ContentAlignment.MiddleCenter;

        welcomeSubtitle.Anchor = AnchorStyles.None;
        welcomeSubtitle.AutoSize = true;
        welcomeSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        welcomeSubtitle.ForeColor = Color.FromArgb(96, 96, 96);
        welcomeSubtitle.Margin = new Padding(0, 4, 0, 0);
        welcomeSubtitle.Name = "welcomeSubtitle";
        welcomeSubtitle.Text = "Capture any part of your screen in seconds.";
        welcomeSubtitle.TextAlign = ContentAlignment.MiddleCenter;

        welcomeSteps.Anchor = AnchorStyles.None;
        welcomeSteps.AutoSize = true;
        welcomeSteps.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        welcomeSteps.ForeColor = Color.FromArgb(45, 45, 45);
        welcomeSteps.Margin = new Padding(0, 32, 0, 0);
        welcomeSteps.Name = "welcomeSteps";
        welcomeSteps.Text = "1.  Press Ctrl+N or click the button below, then drag over the area you want.\n2.  The snip is saved to your Screenshots folder and, if Auto-clipboard is on, copied to your clipboard.\n3.  Press Esc at any time to cancel.";
        welcomeSteps.TextAlign = ContentAlignment.MiddleCenter;

        welcomeNewSnipButton.Anchor = AnchorStyles.None;
        welcomeNewSnipButton.BackColor = Color.FromArgb(0, 120, 212);
        welcomeNewSnipButton.Cursor = Cursors.Hand;
        welcomeNewSnipButton.FlatAppearance.BorderSize = 0;
        welcomeNewSnipButton.FlatStyle = FlatStyle.Flat;
        welcomeNewSnipButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        welcomeNewSnipButton.ForeColor = Color.White;
        welcomeNewSnipButton.Margin = new Padding(0, 32, 0, 0);
        welcomeNewSnipButton.Name = "welcomeNewSnipButton";
        welcomeNewSnipButton.Size = new Size(240, 48);
        welcomeNewSnipButton.Text = "New snip (Ctrl+N)";
        welcomeNewSnipButton.UseVisualStyleBackColor = false;
        welcomeNewSnipButton.Click += NewSnip_Click;

        welcomeHint.Anchor = AnchorStyles.None;
        welcomeHint.AutoSize = true;
        welcomeHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 0);
        welcomeHint.ForeColor = Color.FromArgb(0, 95, 184);
        welcomeHint.Margin = new Padding(0, 40, 0, 0);
        welcomeHint.Name = "welcomeHint";
        welcomeHint.Text = "Your earlier snips are hidden for privacy.\nClick \u25C0 Back to see the most recent one (\u2190 and \u2192 also work).";
        welcomeHint.TextAlign = ContentAlignment.MiddleCenter;

        welcomeLayout.BackColor = SystemColors.Control;
        welcomeLayout.ColumnCount = 1;
        welcomeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        welcomeLayout.Controls.Add(welcomeTitle, 0, 1);
        welcomeLayout.Controls.Add(welcomeSubtitle, 0, 2);
        welcomeLayout.Controls.Add(welcomeSteps, 0, 3);
        welcomeLayout.Controls.Add(welcomeNewSnipButton, 0, 4);
        welcomeLayout.Controls.Add(welcomeHint, 0, 5);
        welcomeLayout.Dock = DockStyle.Fill;
        welcomeLayout.Name = "welcomeLayout";
        welcomeLayout.RowCount = 7;
        welcomeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        welcomeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        welcomeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        welcomeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        welcomeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        welcomeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        welcomeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 600);
        Controls.Add(pictureBox);
        Controls.Add(welcomeLayout);
        Controls.Add(statusStrip);
        Controls.Add(toolStrip);
        Text = "Snippet Tool";
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
        welcomeLayout.ResumeLayout(false);
        welcomeLayout.PerformLayout();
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
    private ToolStripButton autoClipboardButton;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
    private PictureBox pictureBox;
    private TableLayoutPanel welcomeLayout;
    private Label welcomeTitle;
    private Label welcomeSubtitle;
    private Label welcomeSteps;
    private Button welcomeNewSnipButton;
    private Label welcomeHint;
}
