// Takes the screenshots for the README. Built only by the Ekran workflow, together with the app's own sources
// (csc /main:Ekran), so the released exe stays the same. Usage: Ekran.exe <output folder>
// Each picture is the real window on the screen; a gradient window behind them stands in for the desktop.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Interop;
using System.Windows.Threading;
using Media = System.Windows.Media;
using Wpf = System.Windows;
using FormsCursor = System.Windows.Forms.Cursor;

static class Ekran
{
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window, out Box box);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr window, int attribute, out Box box, int size);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

    [StructLayout(LayoutKind.Sequential)]
    struct Box { public int Left, Top, Right, Bottom; }

    static string output;
    static readonly StringBuilder report = new StringBuilder();
    static int failed;

    [STAThread]
    static int Main(string[] args)
    {
        SetProcessDPIAware();
        output = Path.GetFullPath(args.Length > 0 ? args[0] : "ekran");
        Directory.CreateDirectory(output);
        string work = Path.Combine(Path.GetTempPath(), "AllInOne-ekran");
        if (Directory.Exists(work)) Directory.Delete(work, true);
        Directory.CreateDirectory(work);
        Log.Folder = Path.Combine(work, "kayit");
        Prefs.Store = @"Software\AllInOne-ekran"; // the runner's own settings never show
        Lang.English = false;
        // Dates and numbers as a Turkish Windows shows them.
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("tr-TR");
        System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("tr-TR");

        // A short, ordinary path for the preview's address bar.
        string photos = Path.Combine(Path.GetPathRoot(work), "Fotoğraflar", "Tatil fotoğrafları");
        if (Directory.Exists(photos)) Directory.Delete(photos, true);
        Directory.CreateDirectory(photos);
        var files = new List<string>();
        string[] names = { "Kapadokya gün doğumu.jpg", "Ege kıyısı.jpg", "Karadeniz yaylası.jpg", "Akşam göl.jpg" };
        for (int i = 0; i < names.Length; i++)
        {
            string path = Path.Combine(photos, names[i]);
            Landscape(path, i);
            files.Add(path);
        }
        string first = files[0];
        File.WriteAllText(Path.Combine(work, "notlar.txt"), "Alışveriş listesi\n- ekmek\n- peynir\n- zeytin\n", Encoding.UTF8);

        var backdrop = Desktop();
        backdrop.Show();
        Wait(800);
        Note("ekran " + System.Windows.Forms.Screen.PrimaryScreen.Bounds);

        var screen = System.Windows.Forms.Screen.PrimaryScreen.Bounds;
        var middle = new Point(screen.Left + screen.Width / 2, screen.Top + screen.Height / 2);

        Take("menu-gorsel", () =>
        {
            var menu = new RadialMenu();
            menu.Open(middle, Tools.For(new[] { first }), Tools.Title(new[] { first }), Tools.Describe(new[] { first }));
            Wait(700);
            // Hover "Sıkıştır" so that its options open on the outer ring.
            Aim(menu, Tools.For(new[] { first }), "Sıkıştır", 100);
            Wait(900);
            Capture(Handle(menu), "menu-gorsel", 0);
            menu.Close();
        });

        Take("menu-klasor", () =>
        {
            var menu = new RadialMenu();
            var chosen = new[] { photos };
            menu.Open(middle, Tools.For(chosen), Tools.Title(chosen), Tools.Describe(chosen));
            Wait(1200);
            Capture(Handle(menu), "menu-klasor", 0);
            menu.Close();
        });

        Take("sikistir", () => Window(new Editor(files.ToArray(), Mode.Compress).Window, "sikistir", 3500));
        Take("kirp", () => Window(new Editor(new[] { first }, Mode.Crop).Window, "kirp", 3000));
        Take("onizleme", () => Window(new Preview(new[] { first }).Window, "onizleme", 2500));
        // Needs FFmpeg on the search path; without it the video tools are not in the app either (as on a PC).
        if (Images.Ffmpeg != null)
            Take("video-sikistir", () =>
            {
                string clips = Path.Combine(Path.GetPathRoot(work), "Videolar", "Tatil");
                if (Directory.Exists(clips)) Directory.Delete(clips, true);
                Directory.CreateDirectory(clips);
                string[] titles = { "Kapadokya balonlar.mp4", "Ege tekne turu.mp4", "Yayla yürüyüşü.mp4" };
                var videos = new List<string>();
                for (int i = 0; i < titles.Length; i++)
                {
                    string clip = Path.Combine(clips, titles[i]);
                    // A slow zoom over one of the pictures, as a short 1080p film.
                    Run(Images.Ffmpeg, "-hide_banner -loglevel error -y -loop 1 -i \"" + files[i] + "\" -t 8 -r 30 " +
                        "-vf \"scale=3840:-2,zoompan=z='1+0.0015*on':d=240:s=1920x1280:fps=30\" -c:v libx264 -preset veryfast " +
                        "-crf 18 -pix_fmt yuv420p \"" + clip + "\"");
                    videos.Add(clip);
                }
                Window(new VideoWindow(videos.ToArray(), Video.Compressing(28, 0), false).Window, "video-sikistir", 4000);
            });

        Take("adlandir", () =>
        {
            var rename = new RenameWindow(files.ToArray());
            ((System.Windows.Controls.TextBox)rename.Window.FindName("PatternBox")).Text = "Tatil {n} - {ad}";
            Window(rename.Window, "adlandir", 2000);
        });
        Take("ayarlar", () => Window(new Preferences().Window, "ayarlar", 2000));

        Take("islem-karti", () =>
        {
            Job.Show = shown => Hud.Add(shown);
            var job = Job.Begin(Lang.T("Sıkıştırma"), 12);
            for (int i = 0; i < 7; i++) job.Step();
            job.Part(0.4);
            Wait(2600);
            var hud = (Wpf.Window)typeof(Hud).GetField("window", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
            Capture(Handle(hud), "islem-karti", 28);
            job.End(null, Lang.T("İptal edildi"));
            hud.Hide();
        });

        Take("renkler", () =>
        {
            foreach (var hex in new[] { "#E4572E", "#F3A712", "#29335C", "#669BBC", "#A8C686", "#2E294E", "#F2F3F5" })
                ColorStore.Add(ColorTranslator.FromHtml(hex));
            var history = new ColorHistory(middle);
            Assets.Show(history.Window);
            Wait(1200);
            Capture(Handle(history.Window), "renkler", 28);
            history.Window.Close();
        });

        // Last: the overlay covers the whole screen until the program ends.
        Take("ekran-cubugu", () =>
        {
            FormsCursor.Position = middle;
            Snip.Toggle();
            Wait(1800);
            int width = Math.Min(screen.Width, 1100);
            Area(new Rectangle(middle.X - width / 2, screen.Top, width, Math.Min(screen.Height, 260)), "ekran-cubugu");
        });

        File.WriteAllText(Path.Combine(output, "ekran.txt"), report.ToString(), Encoding.UTF8);
        Environment.Exit(failed);
        return failed;
    }

    static void Take(string name, Action shot)
    {
        try
        {
            shot();
            Note("tamam " + name);
        }
        catch (Exception e)
        {
            failed++;
            Note("HATA " + name + ": " + e);
        }
    }

    static void Note(string line)
    {
        report.AppendLine(line);
        File.WriteAllText(Path.Combine(output, "ekran.txt"), report.ToString(), Encoding.UTF8);
    }

    // Shows a window the way the app does, waits for its entrance and content, then photographs it.
    static void Window(Wpf.Window window, string name, int wait)
    {
        var screen = System.Windows.Forms.Screen.PrimaryScreen.Bounds;
        FormsCursor.Position = new Point(screen.Right - 2, screen.Top + 2); // no tooltip, no hover
        Assets.Show(window);
        Wait(wait);
        Capture(Handle(window), name, 28);
        window.Close();
        Wait(300);
    }

    static void Run(string program, string arguments)
    {
        var start = new System.Diagnostics.ProcessStartInfo(program, arguments) { UseShellExecute = false, CreateNoWindow = true };
        using (var process = System.Diagnostics.Process.Start(start))
        {
            if (!process.WaitForExit(120000)) throw new TimeoutException(program);
            if (process.ExitCode != 0) throw new InvalidOperationException(program + " çıkış kodu " + process.ExitCode);
        }
    }

    static IntPtr Handle(Wpf.Window window)
    {
        return new WindowInteropHelper(window).Handle;
    }

    // Puts the pointer over the item with this label and lets the menu follow it.
    static void Aim(RadialMenu menu, Item[] items, string label, double radius)
    {
        int index = Array.FindIndex(items, item => item.Label == Lang.T(label));
        if (index < 0) throw new InvalidOperationException("menüde yok: " + label);
        var centre = FormsCursor.Position; // the menu put the pointer in its middle
        double angle = index * 2 * Math.PI / items.Length;
        for (int step = 1; step <= 10; step++)
        {
            double r = radius * step / 10;
            FormsCursor.Position = new Point(centre.X + (int)(r * Math.Sin(angle)), centre.Y - (int)(r * Math.Cos(angle)));
            menu.Track();
            Wait(30);
        }
    }

    // The window and a margin of the desktop around it, so that its shadow shows.
    static void Capture(IntPtr window, string name, int margin)
    {
        Box box;
        if (DwmGetWindowAttribute(window, 9 /* extended frame bounds */, out box, Marshal.SizeOf(typeof(Box))) != 0)
            GetWindowRect(window, out box);
        Area(Rectangle.FromLTRB(box.Left - margin, box.Top - margin, box.Right + margin, box.Bottom + margin), name);
    }

    static void Area(Rectangle area, string name)
    {
        area.Intersect(System.Windows.Forms.SystemInformation.VirtualScreen);
        if (area.Width < 20 || area.Height < 20) throw new InvalidOperationException("alan boş: " + area);
        using (var picture = new Bitmap(area.Width, area.Height, PixelFormat.Format24bppRgb))
        {
            using (var g = Graphics.FromImage(picture)) g.CopyFromScreen(area.Location, Point.Empty, area.Size);
            picture.Save(Path.Combine(output, name + ".png"), ImageFormat.Png);
        }
    }

    static void Wait(int ms)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
        timer.Tick += (s, e) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    // A calm gradient over the whole screen, like a Windows wallpaper, so the glass and shadows have something behind.
    static Wpf.Window Desktop()
    {
        var bloom = new Media.RadialGradientBrush
        {
            GradientOrigin = new Wpf.Point(0.3, 0.25), Center = new Wpf.Point(0.3, 0.25), RadiusX = 0.9, RadiusY = 0.9
        };
        bloom.GradientStops.Add(new Media.GradientStop(Media.Color.FromRgb(0x6A, 0x8D, 0xD9), 0));
        bloom.GradientStops.Add(new Media.GradientStop(Media.Color.FromRgb(0x2B, 0x3F, 0x8C), 0.45));
        bloom.GradientStops.Add(new Media.GradientStop(Media.Color.FromRgb(0x1A, 0x16, 0x3A), 1));
        var glow = new Media.RadialGradientBrush
        {
            GradientOrigin = new Wpf.Point(0.8, 0.85), Center = new Wpf.Point(0.8, 0.85), RadiusX = 0.55, RadiusY = 0.55
        };
        glow.GradientStops.Add(new Media.GradientStop(Media.Color.FromArgb(0xC0, 0xC8, 0x6B, 0xD8), 0));
        glow.GradientStops.Add(new Media.GradientStop(Media.Color.FromArgb(0, 0xC8, 0x6B, 0xD8), 1));
        var layers = new System.Windows.Controls.Grid { Background = bloom };
        layers.Children.Add(new System.Windows.Controls.Border { Background = glow });
        var bounds = System.Windows.Forms.Screen.PrimaryScreen.Bounds;
        return new Wpf.Window
        {
            WindowStyle = Wpf.WindowStyle.None, ResizeMode = Wpf.ResizeMode.NoResize, ShowInTaskbar = false,
            WindowStartupLocation = Wpf.WindowStartupLocation.Manual, Left = bounds.Left, Top = bounds.Top,
            Width = bounds.Width, Height = bounds.Height, Content = layers, Title = "Masaüstü"
        };
    }

    // A made-up landscape: sky, sun, hills and a lake, in a different light for each number.
    static void Landscape(string path, int kind)
    {
        Color[][] palettes =
        {
            new[] { Color.FromArgb(255, 255, 183, 120), Color.FromArgb(255, 120, 90, 160), Color.FromArgb(255, 176, 96, 72), Color.FromArgb(255, 120, 62, 58) },
            new[] { Color.FromArgb(255, 130, 200, 245), Color.FromArgb(255, 40, 110, 190), Color.FromArgb(255, 90, 150, 110), Color.FromArgb(255, 50, 100, 80) },
            new[] { Color.FromArgb(255, 200, 225, 235), Color.FromArgb(255, 90, 140, 170), Color.FromArgb(255, 60, 130, 70), Color.FromArgb(255, 30, 80, 45) },
            new[] { Color.FromArgb(255, 250, 140, 90), Color.FromArgb(255, 60, 40, 110), Color.FromArgb(255, 70, 60, 110), Color.FromArgb(255, 35, 30, 70) },
        };
        var p = palettes[kind % palettes.Length];
        const int W = 2400, H = 1600;
        using (var image = new Bitmap(W, H))
        using (var g = Graphics.FromImage(image))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var sky = new LinearGradientBrush(new Rectangle(0, 0, W, H * 2 / 3), p[1], p[0], 90f))
                g.FillRectangle(sky, 0, 0, W, H * 2 / 3 + 2);
            int sx = W * (3 + kind) / 9, sy = H * 2 / 5;
            using (var halo = new GraphicsPath())
            {
                halo.AddEllipse(sx - 420, sy - 420, 840, 840);
                using (var glow = new PathGradientBrush(halo) { CenterColor = Color.FromArgb(150, 255, 245, 220), SurroundColors = new[] { Color.FromArgb(0, 255, 245, 220) } })
                    g.FillPath(glow, halo);
            }
            using (var sun = new SolidBrush(Color.FromArgb(255, 255, 244, 214))) g.FillEllipse(sun, sx - 90, sy - 90, 180, 180);
            var noise = new Random(kind + 7);
            for (int layer = 0; layer < 3; layer++)
            {
                var points = new List<PointF> { new PointF(0, H) };
                double baseY = H * (0.48 + layer * 0.07), amp = 180 - layer * 40;
                double a = noise.NextDouble() * 6, b = noise.NextDouble() * 6;
                for (int x = 0; x <= W; x += 20)
                    points.Add(new PointF(x, (float)(baseY + amp * Math.Sin(x / 380.0 + a) * 0.6 + amp * 0.4 * Math.Sin(x / 150.0 + b))));
                points.Add(new PointF(W, H));
                var colour = Mix(p[2], p[3], layer / 2.0);
                colour = Mix(colour, p[1], (2 - layer) * 0.18);
                using (var hill = new SolidBrush(colour)) g.FillPolygon(hill, points.ToArray());
            }
            int lake = H * 4 / 5;
            using (var water = new LinearGradientBrush(new Rectangle(0, lake, W, H - lake), Mix(p[1], p[0], 0.35), Mix(p[1], p[3], 0.5), 90f))
                g.FillRectangle(water, 0, lake, W, H - lake);
            using (var shine = new Pen(Color.FromArgb(90, 255, 250, 235), 6))
                for (int i = 0; i < 9; i++)
                {
                    int y = lake + 30 + i * 32, half = 260 - i * 22;
                    g.DrawLine(shine, sx - half, y, sx + half, y);
                }
            var codec = Array.Find(ImageCodecInfo.GetImageEncoders(), c => c.MimeType == "image/jpeg");
            var settings = new EncoderParameters(1);
            settings.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 92L);
            image.Save(path, codec, settings);
        }
    }

    static Color Mix(Color a, Color b, double t)
    {
        return Color.FromArgb(255, (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }
}
