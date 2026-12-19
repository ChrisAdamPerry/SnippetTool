using System.Diagnostics;

namespace SnippetTool;

public partial class MainForm : Form
{
    private readonly ScreenshotStore _store = new();
    private int _index = -1;
    private bool _snipping;

    public MainForm()
    {
        InitializeComponent();
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? Icon;

        // Start with nothing shown; Back reveals the newest screenshot.
        _store.Refresh();
        ShowCurrent();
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
                    Clipboard.SetImage(snip);
                    _index = _store.Files.FindIndex(f => string.Equals(f, path, StringComparison.OrdinalIgnoreCase));
                }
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

    private void Navigate(int delta)
    {
        int target;
        if (_index < 0)
        {
            // Nothing is shown yet, so Back goes to the newest screenshot and Forward does nothing.
            if (delta >= 0) return;
            target = _store.Files.Count - 1;
        }
        else
        {
            target = _index + delta;
        }

        if (target < 0 || target >= _store.Files.Count) return;
        _index = target;
        ShowCurrent();
    }

    private void Copy_Click(object? sender, EventArgs e)
    {
        if (pictureBox.Image is { } img)
            Clipboard.SetImage(img);
    }

    private void Delete_Click(object? sender, EventArgs e)
    {
        if (_index < 0 || _index >= _store.Files.Count) return;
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
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Delete failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        ShowCurrent();
    }

    private void OpenFolder_Click(object? sender, EventArgs e) =>
        Process.Start(new ProcessStartInfo(_store.Folder) { UseShellExecute = true });

    private void ReleaseImage()
    {
        var old = pictureBox.Image;
        pictureBox.Image = null;
        old?.Dispose();
    }

    private void ShowCurrent()
    {
        ReleaseImage();

        if (_index >= 0 && _index < _store.Files.Count)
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
        else if (_store.Files.Count == 0)
        {
            statusLabel.Text = $"No screenshots yet  |  {_store.Folder}";
        }
        else
        {
            statusLabel.Text = $"{_store.Files.Count} screenshots  |  Click Back to view the latest  |  {_store.Folder}";
        }

        backButton.Enabled = _index < 0 ? _store.Files.Count > 0 : _index > 0;
        forwardButton.Enabled = _index >= 0 && _index < _store.Files.Count - 1;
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
