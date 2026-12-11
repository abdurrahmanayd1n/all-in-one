// What floats at the bottom centre of the screen for each file operation: how far it is and icons to
// pause, continue, finish and undo it. It goes away by itself shortly after the work is over.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using Screen = System.Windows.Forms.Screen;
using Path = System.IO.Path;

static class Hud
{
    static Window window;
    static StackPanel stack;
    static DispatcherTimer tick;
    static System.Drawing.Rectangle screen; // the one the pointer was on when the first card came
    const double Raised = 72; // clear of the taskbar and of what programs keep along their lower edge
    static readonly List<HudCard> cards = new List<HudCard>();

    // On the window thread.
    public static void Add(Job job)
    {
        var card = cards.FirstOrDefault(c => c.Job == job);
        if (card != null)
        {
            card.Revive();
            return;
        }
        if (window == null) Make();
        card = new HudCard(job);
        cards.Add(card);
        stack.Children.Add(card.Root);
        card.Refresh();
        if (!window.IsVisible)
        {
            screen = Screen.FromPoint(System.Windows.Forms.Cursor.Position).WorkingArea;
            window.Show();
        }
        // Showing without activation keeps the old z-order: raise above other topmost windows.
        Native.SetWindowPos(new System.Windows.Interop.WindowInteropHelper(window).Handle, (IntPtr)(-1), 0, 0, 0, 0,
            0x13 /* NOSIZE | NOMOVE | NOACTIVATE */);
        Place();
        RadialMenu.Animate(card.Root, UIElement.OpacityProperty, 0, 1, 220);
        var slide = new TranslateTransform();
        card.Root.RenderTransform = slide;
        RadialMenu.Animate(slide, TranslateTransform.YProperty, 16, 0, 300);
        tick.Start();
    }

    static void Make()
    {
        stack = new StackPanel();
        window = new Window
        {
            WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = Brushes.Transparent, ShowInTaskbar = false,
            ShowActivated = false, Topmost = true, ResizeMode = ResizeMode.NoResize, SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.Manual, Title = "All In One", Content = stack
        };
        IntPtr handle = new System.Windows.Interop.WindowInteropHelper(window).EnsureHandle();
        // A click on a button must not take the keyboard from the program in use; not listed in Alt+Tab.
        Native.SetWindowLong(handle, -20, Native.GetWindowLong(handle, -20) | 0x08000000 | 0x80);
        window.SizeChanged += (s, e) => Place();
        tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
        tick.Tick += (s, e) => Tick();
    }

    static void Place()
    {
        var source = PresentationSource.FromVisual(window);
        if (source == null) return;
        var units = source.CompositionTarget.TransformFromDevice;
        window.Left = (screen.Left + screen.Width / 2.0) * units.M11 - window.ActualWidth / 2;
        window.Top = screen.Bottom * units.M22 - window.ActualHeight - Raised;
    }

    static void Tick()
    {
        foreach (var each in cards.ToList())
        {
            var card = each;
            card.Refresh();
            if (!card.Expired) continue;
            cards.Remove(card);
            RadialMenu.Animate(card.Root, UIElement.OpacityProperty, null, 0, 220, () =>
            {
                stack.Children.Remove(card.Root);
                if (stack.Children.Count == 0) window.Hide();
            });
        }
        if (cards.Count == 0) tick.Stop();
    }
}

class HudCard
{
    // No box and no background: rounded white shapes that a soft shadow keeps readable on any wallpaper. The
    // nearly clear ground only lets the pointer rest on the card between the letters.
    // shortcut: Comfortaa is used where it is installed; embed the font file to look the same everywhere.
    const string Xaml = @"<Grid xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' Width='272' Background='#01000000'
        TextElement.Foreground='White' TextElement.FontFamily='Comfortaa, Segoe UI Variable Display, Segoe UI'
        TextElement.FontWeight='Bold'>
      <Grid.Resources>
        <Style TargetType='Button'>
          <Setter Property='Cursor' Value='Hand'/>
          <Setter Property='FocusVisualStyle' Value='{x:Null}'/>
          <Setter Property='Template'>
            <Setter.Value>
              <ControlTemplate TargetType='Button'>
                <Border x:Name='face' Width='34' Height='28' CornerRadius='14' Background='#01000000'
                        RenderTransformOrigin='0.5,0.5'>
                  <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                </Border>
                <ControlTemplate.Triggers>
                  <Trigger Property='IsMouseOver' Value='True'>
                    <Setter TargetName='face' Property='RenderTransform'>
                      <Setter.Value><ScaleTransform ScaleX='1.25' ScaleY='1.25'/></Setter.Value>
                    </Setter>
                  </Trigger>
                  <Trigger Property='IsPressed' Value='True'><Setter TargetName='face' Property='Opacity' Value='0.6'/></Trigger>
                </ControlTemplate.Triggers>
              </ControlTemplate>
            </Setter.Value>
          </Setter>
        </Style>
      </Grid.Resources>
      <Grid>
        <Grid.Effect><DropShadowEffect Color='Black' BlurRadius='24' ShadowDepth='2' Direction='270' Opacity='0.55'/></Grid.Effect>
        <Grid>
          <Grid.Effect><DropShadowEffect Color='Black' BlurRadius='9' ShadowDepth='1' Direction='270' Opacity='0.75'/></Grid.Effect>
          <StackPanel Margin='16,10,16,8'>
            <StackPanel Orientation='Horizontal' HorizontalAlignment='Center'>
              <Grid Margin='0,0,8,0' VerticalAlignment='Center'>
                <Path x:Name='Glyph' Width='16' Height='16' StrokeThickness='2.2' StrokeStartLineCap='Round'
                      StrokeEndLineCap='Round' StrokeLineJoin='Round'/>
                <TextBlock x:Name='Percent' FontSize='15'/>
              </Grid>
              <TextBlock x:Name='Heading' FontSize='12' VerticalAlignment='Center' MaxWidth='180'
                         TextTrimming='CharacterEllipsis'/>
            </StackPanel>
            <Border x:Name='Track' Width='200' Height='5' CornerRadius='2.5' Background='#55FFFFFF' Margin='0,8,0,0'>
              <Border x:Name='Fill' Height='5' CornerRadius='2.5' HorizontalAlignment='Left' Width='0'/>
            </Border>
            <TextBlock x:Name='Info' FontSize='10.5' Margin='0,7,0,0' TextAlignment='Center' TextWrapping='Wrap'
                       MaxHeight='38' TextTrimming='CharacterEllipsis'/>
            <StackPanel x:Name='Buttons' Orientation='Horizontal' HorizontalAlignment='Center' Margin='0,3,0,0'/>
          </StackPanel>
        </Grid>
      </Grid>
    </Grid>";

    const string White = "#FFFFFF", Blue = "#5AB0FF", Green = "#7BE59A", Amber = "#FFC27A", Red = "#FF948C";
    const double Track = 200; // the width of the progress line

    // The icons, drawn on a 16 × 16 field with round ends and corners.
    const string PauseIcon = "M5.5,3.5 L5.5,12.5 M10.5,3.5 L10.5,12.5", PlayIcon = "M5.5,3.8 L12,8 L5.5,12.2 Z",
        CheckIcon = "M3,8.5 L6.5,12 L13,4.5", UndoIcon = "M6,3 L2.8,6.2 L6,9.4 M3,6.2 L9.8,6.2 C14.4,6.2 14.4,13 9.8,13 L7.5,13",
        CloseIcon = "M4.5,4.5 L11.5,11.5 M11.5,4.5 L4.5,11.5", WorkIcon = "M8,2.8 A5.2,5.2 0 1 1 2.8,8",
        WarnIcon = "M8,3.5 L8,9 M8,12.4 L8,12.5", FolderIcon = "M2.5,11.5 L2.5,4.5 Q2.5,3.5 3.5,3.5 L6,3.5 L7.8,5.3"
            + " L12.5,5.3 Q13.5,5.3 13.5,6.3 L13.5,11.5 Q13.5,12.5 12.5,12.5 L3.5,12.5 Q2.5,12.5 2.5,11.5 Z";

    public readonly Job Job;
    public readonly Grid Root = (Grid)XamlReader.Parse(Xaml);
    public bool Expired;
    readonly Stopwatch lingering = new Stopwatch(); // since the work was over
    string shown; // the state the buttons were made for

    public HudCard(Job job)
    {
        Job = job;
    }

    T Get<T>(string name) where T : class { return (T)Root.FindName(name); }

    public void Revive()
    {
        Expired = false;
        lingering.Reset();
    }

    static Brush Colour(string value)
    {
        return (Brush)new BrushConverter().ConvertFromString(value);
    }

    public void Refresh()
    {
        var state = Job.State;
        bool running = state == JobState.Running, over = state == JobState.Done || state == JobState.Undone;
        string key = state + " " + Job.Paused + Job.Stopping + Job.CanUndo + (Job.Total > 1) + (Job.Problem != null);
        if (key != shown)
        {
            shown = key;
            lingering.Reset();
            Buttons(state);
        }

        // A single piece of work that reports nothing on the way gets a moving bar instead of a number.
        bool measured = Job.Total > 1 || Job.Fraction > 0;
        string glyph, colour, info;
        if (running)
        {
            glyph = Job.Undoing ? UndoIcon : Job.Paused ? PauseIcon : WorkIcon;
            colour = Job.Undoing || Job.Paused ? Amber : Blue;
            var stats = new List<string>();
            if (Job.Paused) stats.Add(Lang.T("durduruldu"));
            if (Job.Total > 1) stats.Add(Job.Done + " / " + Job.Total);
            stats.Add(Video.Clock(Job.Elapsed.TotalSeconds));
            double? left = Job.Remaining;
            if (left != null) stats.Add(Lang.T("kalan ~") + Video.Clock(Math.Ceiling(left.Value)));
            if (Job.Bytes > 0) stats.Add(Images.Size(Job.Bytes));
            info = Job.Undoing ? Lang.T("Geri almak için duruluyor…")
                : Job.Finishing ? Lang.T("Süren dosyalar tamamlanıyor; yenisine başlanmayacak.")
                : string.Join("  ·  ", stats);
        }
        else if (state == JobState.Undoing)
        {
            glyph = UndoIcon;
            colour = Amber;
            info = Lang.T("Geri alınıyor…");
        }
        else if (state == JobState.Undone)
        {
            glyph = UndoIcon;
            colour = Green;
            info = Lang.T("Her şey işlemden önceki haline döndü.");
        }
        else
        {
            bool bad = Job.Problem != null || Job.Error != null || Job.Result != null && Job.Result.Failed > 0;
            glyph = bad ? WarnIcon : CheckIcon;
            colour = bad ? Red : Green;
            info = Job.Problem != null ? Lang.T("geri alınamayanlar var") + "  ·  " + Job.Problem
                : Job.Error != null ? Lang.T("yapılamadı") + "  ·  " + Job.Error
                : (Job.Finishing ? Lang.T("erken bitirildi") + "  ·  " : "")
                    + (Job.Result == null ? Lang.T("Tamamlandı.") : Job.Result.Text.Replace("\n", "  ·  "));
        }
        bool number = running && measured && !Job.Undoing;
        Get<TextBlock>("Percent").Text = number ? Lang.Percent((int)(Job.Fraction * 100)) : "";
        Get<TextBlock>("Percent").Foreground = Colour(Job.Paused ? Amber : White);
        var icon = Get<System.Windows.Shapes.Path>("Glyph");
        icon.Data = Geometry.Parse(glyph);
        icon.Visibility = number ? Visibility.Collapsed : Visibility.Visible;
        // The arc turns while the work is going on.
        icon.RenderTransform = glyph == WorkIcon ? new RotateTransform(Environment.TickCount % 900 * 0.4, 8, 8) : null;
        icon.Stroke = Colour(colour);
        Get<TextBlock>("Heading").Text = Job.Title;
        Get<TextBlock>("Info").Text = info;

        // Once the work is over the bar shows how long the card stays; the pointer on it holds it.
        var fill = Get<Border>("Fill");
        fill.Background = Colour(colour);
        fill.Margin = new Thickness(0);
        if (over)
        {
            // A card with nothing to say or to undo (a declined question) goes at once.
            double life = state == JobState.Undone ? 3.5 : Job.Problem != null ? 30
                : Job.CanUndo ? 8 : Job.Result != null || Job.Error != null ? 4 : 0;
            if (!lingering.IsRunning || Root.IsMouseOver) lingering.Restart();
            double rest = life - lingering.Elapsed.TotalSeconds;
            fill.Width = Track * Math.Max(0, life > 0 ? rest / life : 0);
            if (rest <= 0) Expired = true;
        }
        else if (running && measured) fill.Width = Track * Job.Fraction;
        else
        {
            fill.Width = Track * 0.3;
            double at = Job.Paused ? 0.35 : Environment.TickCount % 1400 / 1400.0;
            fill.Margin = new Thickness(Track * (at * 1.3 - 0.3), 0, 0, 0);
        }
    }

    // Icons only; the words are in the tooltips and in the names screen readers say.
    void Buttons(JobState state)
    {
        var row = Get<StackPanel>("Buttons");
        row.Children.Clear();
        const string back = "Yapılanları sil, her şeyi eski haline döndür";
        if (state == JobState.Running)
        {
            if (Job.Undoing) return;
            if (!Job.Finishing)
            {
                if (Job.Paused) Add(PlayIcon, "Devam et", "Kaldığı yerden sürdür", Job.Resume, Blue);
                else Add(PauseIcon, "Durdur", "İşlemi beklet", Job.Pause);
                if (Job.Total > 1)
                    Add(CheckIcon, "Bitir", "Süren dosyaları tamamla, yenisine başlama; yapılanlar kalır", Job.Finish);
            }
            Add(UndoIcon, "Geri al", back, Job.Undo);
        }
        else if (state != JobState.Undoing)
        {
            if (state == JobState.Done && Job.Result != null && Job.Result.File != null)
                Add(FolderIcon, "Klasörde göster", null, () => Toast.Reveal(Job.Result.File));
            if (Job.CanUndo) Add(UndoIcon, "Geri al", back, Job.Undo);
            Add(CloseIcon, "Kapat", null, () => Expired = true);
        }
    }

    void Add(string glyph, string label, string tip, Action run, string colour = White)
    {
        string name = Lang.T(label);
        var icon = new System.Windows.Shapes.Path { Data = Geometry.Parse(glyph), Width = 16, Height = 16,
            Stroke = Colour(colour), StrokeThickness = 2, StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round };
        var button = new Button { Content = icon,
            ToolTip = tip == null ? name : name + ": " + Lang.T(tip) };
        AutomationProperties.SetName(button, name);
        button.Click += (s, e) =>
        {
            run();
            Refresh();
        };
        Get<StackPanel>("Buttons").Children.Add(button);
    }
}
