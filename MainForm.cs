using System.Diagnostics;

namespace SnippetTool;

public partial class MainForm : Form
{
    private readonly ScreenshotStore _store = new();
    private readonly AppSettings _settings = AppSettings.Load();
    private int _index = -1;
    private bool _showingWelcome = true;
    private bool _snipping;

    public MainForm()
    {
        InitializeComponent();
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? Icon;
        autoClipboardButton.Checked = _settings.AutoClipboard;

        _store.Refresh();
        _index = _store.Files.Count - 1;
        ShowCurrent();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _ = NewSnipAsync();
    }

    private async void NewSnip_Click(object? sender, EventArgs e) => await NewSnipAsync();

    private async Task NewSnipAsync()
    {
        if (_snipping) return;
        _snipping = true;
        try
        {
            // Get this window out of the way before grabbing the screen.
            var previousState = WindowState;
            WindowState = FormWindowState.Minimized;
            await Task.Delay(300);

            var bounds = SystemInformation.VirtualScreen;
            using var screen = new Bitmap(bounds.Width, bounds.Height);
            using (var g = Graphics.FromImage(screen))
                g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);

            using var overlay = new SnipOverlay(screen, bounds);
            var result = overlay.ShowDialog();

            WindowState = previousState == FormWindowState.Minimized ? FormWindowState.Normal : previousState;
            Activate();

            if (result == DialogResult.OK && overlay.SelectedImage is { } snip)
            {
                using (snip)
                {
                    var path = _store.Save(snip);
                    if (_settings.AutoClipboard)
                        Clipboard.SetImage(snip);
                    _index = _store.Files.FindIndex(f => string.Equals(f, path, StringComparison.OrdinalIgnoreCase));
                }
                _showingWelcome = false;
                ShowCurrent();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Snip failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _snipping = false;
        }
    }

    private void Back_Click(object? sender, EventArgs e) => Navigate(-1);

    private void Forward_Click(object? sender, EventArgs e) => Navigate(1);

    // The welcome screen sits just past the newest snip, so Back from it reveals the newest snip.
    private int Position => _showingWelcome ? _store.Files.Count : _index;

    private void Navigate(int delta)
    {
        var target = Position + delta;
        if (target < 0 || target > _store.Files.Count) return;
        _showingWelcome = target == _store.Files.Count;
        if (!_showingWelcome) _index = target;
        ShowCurrent();
    }

    private void Copy_Click(object? sender, EventArgs e)
    {
        if (pictureBox.Image is { } img)
            Clipboard.SetImage(img);
    }

    private void Delete_Click(object? sender, EventArgs e)
    {
        if (_showingWelcome || _index < 0 || _index >= _store.Files.Count) return;
        var path = _store.Files[_index];
        if (MessageBox.Show(this, $"Delete \"{Path.GetFileName(path)}\"?", "Delete screenshot",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            ReleaseImage();
            File.Delete(path);
            _store.Refresh();
            _index = Math.Min(_index, _store.Files.Count - 1);
            _showingWelcome = _store.Files.Count == 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Delete failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        ShowCurrent();
    }

    private void OpenFolder_Click(object? sender, EventArgs e) =>
        Process.Start(new ProcessStartInfo(_store.Folder) { UseShellExecute = true });

    private void AutoClipboard_Click(object? sender, EventArgs e)
    {
        _settings.AutoClipboard = autoClipboardButton.Checked;
        try
        {
            _settings.Save();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Could not save setting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ReleaseImage()
    {
        var old = pictureBox.Image;
        pictureBox.Image = null;
        old?.Dispose();
    }

    private void ShowCurrent()
    {
        ReleaseImage();
        welcomeLayout.Visible = _showingWelcome;
        pictureBox.Visible = !_showingWelcome;

        if (_showingWelcome)
        {
            statusLabel.Text = $"Ready  |  {_store.Folder}";
        }
        else
        {
            var path = _store.Files[_index];
            try
            {
                pictureBox.Image = ScreenshotStore.Load(path);
                statusLabel.Text = $"{_index + 1} of {_store.Files.Count}  |  {Path.GetFileName(path)}  |  {_store.Folder}";
            }
            catch (Exception ex)
            {
                statusLabel.Text = $"Could not load {Path.GetFileName(path)}: {ex.Message}";
            }
        }

        backButton.Enabled = Position > 0;
        forwardButton.Enabled = Position < _store.Files.Count;
        copyButton.Enabled = deleteButton.Enabled = pictureBox.Image is not null;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Left:
                Navigate(-1);
                return true;
            case Keys.Right:
                Navigate(1);
                return true;
            case Keys.Control | Keys.N:
                _ = NewSnipAsync();
                return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
