using System.Globalization;
using System.Windows;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
using MessageBox = System.Windows.MessageBox;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace KROMA;

public partial class MainWindow : Window
{
    private readonly ControllerService _controller = new();
    private readonly DispatcherTimer _frameTimer = new() { Interval = TimeSpan.FromMilliseconds(35) };
    private readonly DispatcherTimer _scanTimer = new() { Interval = TimeSpan.FromSeconds(2) };
    private List<Color> _sequence = [ColorFromHex("#2583FF"), ColorFromHex("#00D4FF"), ColorFromHex("#FF4D9D")];
    private string _mode = "Solid";
    private Color _solid = ColorFromHex("#2583FF");
    private DateTime _started = DateTime.UtcNow;
    private bool _wasConnected;

    public MainWindow()
    {
        InitializeComponent();
        _frameTimer.Tick += (_, _) => RenderFrame();
        _scanTimer.Tick += (_, _) => ScanController();
        RefreshProfiles();
        ScanController();
        _scanTimer.Start();
        _frameTimer.Start();
    }

    private void ScanController()
    {
        bool connected = _controller.Connect();
        if (connected)
        {
            ConnectionDot.Fill = new SolidColorBrush(Color.FromRgb(52, 211, 153));
            ConnectionText.Text = _controller.ControllerName + " connected";
            DeviceModel.Text = _controller.ControllerName;
            if (!_wasConnected) RenderFrame();
        }
        else
        {
            ConnectionDot.Fill = new SolidColorBrush(Color.FromRgb(245, 158, 11));
            ConnectionText.Text = "Connect a controller by USB";
            DeviceModel.Text = "No controller detected";
        }
        _wasConnected = connected;
    }

    private void RenderFrame()
    {
        double t = (DateTime.UtcNow - _started).TotalSeconds * SpeedSlider.Value;
        Color colour = _mode switch
        {
            "Rainbow" => FromHsv((t * 70) % 360, 0.92, 1),
            "Cycle" => InterpolateSequence(t),
            "Pulse" => Scale(_solid, 0.15 + 0.85 * (0.5 + 0.5 * Math.Sin(t * 2.2))),
            _ => _solid
        };
        colour = Scale(colour, BrightnessSlider.Value);
        PreviewLight.Fill = new SolidColorBrush(colour);
        ColourSwatch.Background = new SolidColorBrush(colour);
        PickerSwatch.Background = new SolidColorBrush(_solid);
        HexLabel.Text = $"#{colour.R:X2}{colour.G:X2}{colour.B:X2}";
        if (_controller.IsConnected)
            _controller.SetLightbar(colour.R, colour.G, colour.B);
    }

    private Color InterpolateSequence(double t)
    {
        if (_sequence.Count == 0) return _solid;
        if (_sequence.Count == 1) return _sequence[0];
        double position = (t * 0.28) % _sequence.Count;
        int index = (int)Math.Floor(position);
        double fraction = position - index;
        Color a = _sequence[index % _sequence.Count];
        Color b = _sequence[(index + 1) % _sequence.Count];
        return Color.FromRgb(Lerp(a.R, b.R, fraction), Lerp(a.G, b.G, fraction), Lerp(a.B, b.B, fraction));
    }

    private static byte Lerp(byte a, byte b, double t) => (byte)Math.Clamp((int)Math.Round(a + (b - a) * t), 0, 255);
    private static Color Scale(Color c, double factor) => Color.FromRgb((byte)(c.R * factor), (byte)(c.G * factor), (byte)(c.B * factor));

    private static Color FromHsv(double hue, double saturation, double value)
    {
        double c = value * saturation, x = c * (1 - Math.Abs((hue / 60 % 2) - 1)), m = value - c;
        (double r, double g, double b) = hue switch
        {
            < 60 => (c, x, 0d), < 120 => (x, c, 0d), < 180 => (0d, c, x),
            < 240 => (0d, x, c), < 300 => (x, 0d, c), _ => (c, 0d, x)
        };
        return Color.FromRgb((byte)((r + m) * 255), (byte)((g + m) * 255), (byte)((b + m) * 255));
    }

    private static Color ColorFromHex(string value)
    {
        string hex = value.Trim().TrimStart('#');
        if (hex.Length != 6) return Colors.White;
        return Color.FromRgb(byte.Parse(hex[..2], NumberStyles.HexNumber), byte.Parse(hex[2..4], NumberStyles.HexNumber), byte.Parse(hex[4..6], NumberStyles.HexNumber));
    }

    private List<Color> ReadSequence()
    {
        var colours = new List<Color>();
        foreach (string part in SequenceInput.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            try { colours.Add(ColorFromHex(part)); } catch { }
        }
        return colours.Count > 0 ? colours : [_solid];
    }

    private void Solid_Click(object sender, RoutedEventArgs e) { _mode = "Solid"; _started = DateTime.UtcNow; RenderFrame(); }
    private void Rainbow_Click(object sender, RoutedEventArgs e) { _mode = "Rainbow"; _started = DateTime.UtcNow; RenderFrame(); }
    private void Cycle_Click(object sender, RoutedEventArgs e) { _sequence = ReadSequence(); _mode = "Cycle"; _started = DateTime.UtcNow; RenderFrame(); }
    private void Pulse_Click(object sender, RoutedEventArgs e) { _mode = "Pulse"; _started = DateTime.UtcNow; RenderFrame(); }

    private void ChooseColour_Click(object sender, RoutedEventArgs e)
    {
        using var dialog = new System.Windows.Forms.ColorDialog
        {
            Color = System.Drawing.Color.FromArgb(_solid.R, _solid.G, _solid.B),
            FullOpen = true,
            AnyColor = true
        };
        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
        _solid = Color.FromRgb(dialog.Color.R, dialog.Color.G, dialog.Color.B);
        _mode = "Solid";
        _started = DateTime.UtcNow;
        RenderFrame();
    }


    private void PresetBlue_Click(object sender, RoutedEventArgs e) => ApplyPreset("#2583FF");
    private void PresetPurple_Click(object sender, RoutedEventArgs e) => ApplyPreset("#9B6DFF");
    private void PresetCyan_Click(object sender, RoutedEventArgs e) => ApplyPreset("#00D4FF");
    private void PresetPink_Click(object sender, RoutedEventArgs e) => ApplyPreset("#FF4D9D");
    private void PresetAmber_Click(object sender, RoutedEventArgs e) => ApplyPreset("#FFB020");
    private void PresetYellow_Click(object sender, RoutedEventArgs e) => ApplyPreset("#F5E642");
    private void PresetWhite_Click(object sender, RoutedEventArgs e) => ApplyPreset("#FFFFFF");

    private void ApplyPreset(string hex)
    {
        _solid = ColorFromHex(hex);
        _mode = "Solid";
        _started = DateTime.UtcNow;
        RenderFrame();
    }

    private void Settings_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (IsLoaded) RenderFrame();
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        _mode = "Solid";
        _started = DateTime.UtcNow;
        RenderFrame();
    }

    private void SaveProfile_Click(object sender, RoutedEventArgs e)
    {
        var profile = new LightingProfile
        {
            Name = ProfileNameInput.Text,
            Mode = _mode,
            Colours = (_mode == "Solid" || _mode == "Pulse" ? [_solid] : _sequence).Select(c => $"#{c.R:X2}{c.G:X2}{c.B:X2}").ToArray(),
            Speed = SpeedSlider.Value,
            Brightness = BrightnessSlider.Value
        };
        try { LightingProfile.Save(profile); RefreshProfiles(); MessageBox.Show("Profile saved on this PC.", "KROMA", MessageBoxButton.OK, MessageBoxImage.Information); }
        catch (Exception ex) { MessageBox.Show("Could not save profile: " + ex.Message, "KROMA", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void LoadProfile_Click(object sender, RoutedEventArgs e)
    {
        if (ProfileList.SelectedItem is not string name) return;
        LightingProfile? profile = LightingProfile.Load(name);
        if (profile is null) return;
        ProfileNameInput.Text = profile.Name;
        SpeedSlider.Value = Math.Clamp(profile.Speed, 0.2, 3);
        BrightnessSlider.Value = Math.Clamp(profile.Brightness, 0.05, 1);
        _sequence = profile.Colours.Select(ColorFromHex).ToList();
        _solid = _sequence.FirstOrDefault(ColorFromHex("#2583FF"));
        SequenceInput.Text = string.Join(", ", profile.Colours);
        
        _mode = profile.Mode is "Rainbow" or "Cycle" or "Pulse" ? profile.Mode : "Solid";
        _started = DateTime.UtcNow;
        RenderFrame();
    }

    private void RefreshProfiles_Click(object sender, RoutedEventArgs e) => RefreshProfiles();
    private void RefreshProfiles()
    {
        ProfileList.ItemsSource = LightingProfile.ListProfiles().ToList();
        if (ProfileList.Items.Count > 0) ProfileList.SelectedIndex = 0;
    }

    protected override void OnClosed(EventArgs e)
    {
        _frameTimer.Stop();
        _scanTimer.Stop();
        _controller.Dispose();
        base.OnClosed(e);
    }
}
