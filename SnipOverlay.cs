namespace SnippetTool;

/// <summary>
///  Full-virtual-screen overlay showing a frozen, dimmed screenshot. The user drags
///  to select a region; the result is exposed through <see cref="SelectedImage"/>.
/// </summary>
internal sealed class SnipOverlay : Form
{
    private readonly Bitmap _screen;
    private readonly Rectangle _screenBounds;
    private Point _start;
    private Rectangle _selection;
    private bool _dragging;

    public Bitmap? SelectedImage { get; private set; }

    public SnipOverlay(Bitmap screen, Rectangle screenBounds)
    {
        _screen = screen;
        _screenBounds = screenBounds;

        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = screenBounds;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        Cursor = Cursors.Cross;
        KeyPreview = true;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        // Take keyboard focus so Esc cancels without the user having to click first.
        Activate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.DrawImage(_screen, 0, 0, _screen.Width, _screen.Height);

        using var dim = new SolidBrush(Color.FromArgb(110, 0, 0, 0));
        if (_selection.Width > 0 && _selection.Height > 0)
        {
            // Dim everything except the selection.
            var region = new Region(ClientRectangle);
            region.Exclude(_selection);
            g.FillRegion(dim, region);
            region.Dispose();

            g.DrawImage(_screen, _selection, _selection, GraphicsUnit.Pixel);
            using var pen = new Pen(Color.White, 2);
            g.DrawRectangle(pen, _selection);
        }
        else
        {
            g.FillRectangle(dim, ClientRectangle);
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        _dragging = true;
        _start = e.Location;
        _selection = Rectangle.Empty;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (!_dragging) return;
        _selection = Normalize(_start, e.Location);
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (!_dragging || e.Button != MouseButtons.Left) return;
        _dragging = false;
        _selection = Normalize(_start, e.Location);
        _selection.Intersect(new Rectangle(Point.Empty, _screen.Size));

        if (_selection.Width < 2 || _selection.Height < 2)
        {
            _selection = Rectangle.Empty;
            Invalidate();
            return;
        }

        SelectedImage = _screen.Clone(_selection, _screen.PixelFormat);
        DialogResult = DialogResult.OK;
        Close();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
        base.OnKeyDown(e);
    }

    private static Rectangle Normalize(Point a, Point b) =>
        Rectangle.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
}
