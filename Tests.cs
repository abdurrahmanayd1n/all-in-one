// The self-test of the screen capture, shortcuts, video cutting and joining, PDF, table and preview tools.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Path = System.IO.Path;

static class Tests
{
    static bool ok;
    static string report;

    // A failed check is named in the report file, as a windowed program has nowhere to print.
    static void Expect(bool held, string name)
    {
        if (held) return;
        ok = false;
        File.AppendAllText(report, name + Environment.NewLine);
    }

    public static bool Run(string folder)
    {
        ok = true;
        report = Path.Combine(Path.GetTempPath(), "AllInOne-test.txt");
        File.Delete(report);
        string dir = Path.Combine(folder, "yeni");
        Directory.CreateDirectory(dir);
        try
        {
            // Each part is noted before it runs: after a crash the last note says where it happened.
            Note("radyal menu"); RadialChecks();
            Note("tuslar"); Keys();
            Note("goruntu"); Capture(dir);
            Note(Video.Available ? "video, FFmpeg ile; kodlayicilar: " + string.Join(",", Encoders.Working) : "video"); Videos(dir);
            Note("pdf"); Pdfs(dir);
            Note("tablo"); Tables();
            Note("onizleme"); Previews(dir);
            Note("kayan"); Scrolling();
            Note("ses"); Sounds(dir);
            Note("dosya araclari"); FileTools(dir);
            Note("ingilizce"); InEnglish(dir);
            Note("hiz"); Parallels(dir);
            Note("geri alma"); Jobs(dir);
            Note("bitti");
        }
        catch (Exception e) { Expect(false, e.ToString()); }
        return ok;
    }

    // Choosing by direction: every slice is found from its middle to just before its edges, near and far;
    // the centre cancels; the highlighted slice moves straight away from the centre.
    static void RadialChecks()
    {
        int c;
        Func<double, double, double> X = (radius, degrees) => radius * Math.Sin(degrees * Math.PI / 180);
        Func<double, double, double> Y = (radius, degrees) => -radius * Math.Cos(degrees * Math.PI / 180);
        for (int n = 2; n <= 8; n++)
        {
            var counts = new int[n];
            double step = 360.0 / n;
            for (int i = 0; i < n; i++)
                foreach (double radius in new[] { 60.0, 100, 400, 2000 })
                    foreach (double off in new[] { 0, -step / 2 + 1, step / 2 - 1 })
                    {
                        double angle = i * step + off;
                        int found = RadialMenu.Hit(X(radius, angle), Y(radius, angle), counts, -1, out c);
                        Expect(found == i && c == -1, "radyal yon: " + n + " dilim, " + angle + " derece, " + radius + " uzaklik -> " + found);
                    }
            foreach (double radius in new[] { 0.0, 1, 30, 55.9 })
                for (double angle = 0; angle < 360; angle += 45)
                    Expect(RadialMenu.Hit(X(radius, angle), Y(radius, angle), counts, -1, out c) == -1 && c == -1,
                        "radyal merkez iptal: " + n + " dilim, " + radius + " uzaklik");
        }
        // The centre cancels even while an item's outer ring is open.
        Expect(RadialMenu.Hit(10, -10, new[] { 4, 4, 0 }, 0, out c) == -1 && c == -1, "radyal merkez iptal, acik halka");
        Func<System.Windows.Vector, double, double, bool> near = (v, x, y) => Math.Abs(v.X - x) < 1e-9 && Math.Abs(v.Y - y) < 1e-9;
        Expect(near(RadialMenu.Outward(0, 5), 0, -5) && near(RadialMenu.Outward(90, 5), 5, 0)
            && near(RadialMenu.Outward(180, 5), 0, 5) && near(RadialMenu.Outward(270, 5), -5, 0)
            && near(RadialMenu.Outward(123, 0), 0, 0) && Math.Abs(RadialMenu.Outward(37, 5).Length - 5) < 1e-9, "radyal disari kayma");
    }

    static void Note(string part)
    {
        File.AppendAllText(report, "> " + part + Environment.NewLine);
    }

    // Texts of a window that still carry letters English does not have.
    static void Turkish(System.Windows.DependencyObject item, List<string> found)
    {
        var block = item as System.Windows.Controls.TextBlock;
        var holder = item as System.Windows.Controls.ContentControl;
        var element = item as System.Windows.FrameworkElement;
        var window = item as System.Windows.Window;
        foreach (var text in new object[] { block == null ? null : block.Text, holder == null ? null : holder.Content,
            element == null ? null : element.ToolTip, window == null ? null : window.Title }.OfType<string>())
            if ((text.IndexOfAny("çğışÇĞİŞ".ToCharArray()) >= 0 || Lang.T(text) != text) && !text.Contains("Türkçe") && !text.Contains(Path.GetTempPath()))
                found.Add(text);
        foreach (var child in System.Windows.LogicalTreeHelper.GetChildren(item).OfType<System.Windows.DependencyObject>())
            Turkish(child, found);
    }

    static void InEnglish(string dir)
    {
        string folder = Path.Combine(dir, "en");
        Directory.CreateDirectory(folder);
        string picture = Path.Combine(folder, "a.png"), second = Path.Combine(folder, "b.png"), pdf = Path.Combine(folder, "a.pdf");
        using (var drawn = new Bitmap(40, 30)) drawn.Save(picture, System.Drawing.Imaging.ImageFormat.Png);
        File.Copy(picture, second);
        MakePdf(pdf, 2);
        Lang.English = true;
        try
        {
            Expect(Lang.T("Ayarlar") == "Settings" && Lang.T("bilinmeyen") == "bilinmeyen" && Lang.Percent(5) == "5%", "ceviri");
            var windows = new List<System.Windows.Window>();
            foreach (Mode mode in Enum.GetValues(typeof(Mode))) windows.Add(new Editor(new[] { picture, second }, mode).Window);
            windows.Add(new Reader(new[] { picture, second }).Window);
            windows.Add(new Preferences().Window);
            windows.Add(new RenameWindow(new[] { picture, second }).Window);
            windows.Add(new ZipWindow(new[] { folder }, false).Window);
            windows.Add(new SizeWindow(new[] { folder }).Window);
            windows.Add(new UsersWindow(new[] { picture }).Window);
            windows.Add(new PdfWindow(new[] { pdf }).Window);
            windows.Add(new PdfWindow(new[] { pdf, pdf }).Window);
            windows.Add(new TableWindow(new[] { new[] { "a" } }, Images.Load(picture).Pixels).Window);
            windows.Add(new Preview(new[] { picture, second }).Window);
            var twins = new DuplicatesWindow(new[] { folder });
            twins.List(Duplicates.Find(new[] { folder }, text => { }, () => false));
            windows.Add(twins.Sheet.Window);
            windows.Add(new OrganizeWindow(folder).Sheet.Window);
            var sums = new ChecksumWindow(new[] { picture });
            sums.Add(Checksum.Of(picture, p => { }, () => false));
            windows.Add(sums.Sheet.Window);
            if (Video.Available)
                foreach (VideoTask task in Enum.GetValues(typeof(VideoTask)))
                    windows.Add(new VideoWindow(new[] { picture, second }, new VideoJob { Task = task }, false).Window);
            var left = new List<string>();
            foreach (var window in windows)
            {
                Turkish(window, left);
                window.Close();
            }
            var items = new List<Item>();
            foreach (var selection in new[] { new[] { picture }, new[] { folder }, new[] { pdf }, new[] { pdf, pdf } })
                items.AddRange(Tools.For(selection));
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Children != null) items.AddRange(items[i].Children);
                left.AddRange(new[] { items[i].Label, items[i].Hint }.Where(t => t != null
                    && t.IndexOfAny("çğışÇĞİŞ".ToCharArray()) >= 0));
            }
            Expect(left.Count == 0, "cevrilmemis: " + string.Join(" | ", left.Distinct()));
        }
        finally { Lang.English = false; }
    }

    // A tall page seen through a low window with a fixed header and footer, scrolled in uneven steps.
    static void Scrolling()
    {
        const int Width = 240, View = 300, Top = 28, Bottom = 18, Tall = 1400;
        var random = new Random(7);
        Func<int, Bitmap> noise = height =>
        {
            var made = new Bitmap(Width, height);
            using (var g = Graphics.FromImage(made))
            {
                g.Clear(Color.White);
                for (int y = 0; y < height; y += 4)
                    for (int x = 0; x < Width; x += 12)
                    {
                        int grey = random.Next(256);
                        using (var brush = new SolidBrush(Color.FromArgb(grey, grey, grey))) g.FillRectangle(brush, x, y, 12, 4);
                    }
            }
            return made;
        };
        using (var page = noise(Tall))
        using (var header = noise(Top))
        using (var footer = noise(Bottom))
        using (var result = new LongPicture())
        {
            int body = View - Top - Bottom;
            Func<int, Bitmap> at = scrolled =>
            {
                var frame = new Bitmap(Width, View);
                using (var g = Graphics.FromImage(frame))
                {
                    g.DrawImage(header, new Rectangle(0, 0, Width, Top), new Rectangle(0, 0, Width, Top), GraphicsUnit.Pixel);
                    g.DrawImage(page, new Rectangle(0, Top, Width, body), new Rectangle(0, scrolled, Width, body), GraphicsUnit.Pixel);
                    g.DrawImage(footer, new Rectangle(0, View - Bottom, Width, Bottom), new Rectangle(0, 0, Width, Bottom),
                        GraphicsUnit.Pixel);
                }
                return frame;
            };
            var latest = at(0);
            result.Add(latest, 0, View);
            var stitch = new Stitch(Scroller.Rows(latest));
            bool moved = true;
            int offset = 0, drop, from, to;
            foreach (int step in new[] { 90, 90, 120, 37, 90, 150, 90 })
            {
                offset += step;
                var next = at(offset);
                moved &= stitch.Add(Scroller.Rows(next), out drop, out from, out to) == Stitch.Found.Moved;
                result.Drop(drop);
                result.Add(next, from, to);
                latest.Dispose();
                latest = next;
            }
            Expect(moved && stitch.Add(Scroller.Rows(latest), out drop, out from, out to) == Stitch.Found.Still, "kaydirma bulunur");
            using (var other = noise(View))
                Expect(stitch.Add(Scroller.Rows(other), out drop, out from, out to) == Stitch.Found.Lost, "ilgisiz kare");
            result.Add(latest, stitch.Rest, View);
            latest.Dispose();
            using (var whole = result.Compose())
            {
                bool same = whole.Height == Top + body + offset + Bottom;
                for (int y = 0; same && y < whole.Height; y += 3)
                    for (int x = 0; same && x < Width; x += 7)
                    {
                        var wanted = y < Top ? header.GetPixel(x, y) : y >= whole.Height - Bottom
                            ? footer.GetPixel(x, y - (whole.Height - Bottom)) : page.GetPixel(x, y - Top);
                        same = whole.GetPixel(x, y).ToArgb() == wanted.ToArgb();
                    }
                Expect(same, "uzun goruntu " + whole.Height);
            }
        }
        var now = new Rectangle(100, 100, 200, 100);
        Expect(PinShot.Zoomed(now, new Size(200, 100), 2) == new Rectangle(0, 50, 400, 200)
            && PinShot.Zoomed(now, new Size(200, 100), 0.01).Size == new Size(40, 30), "sabit goruntu boyutu");
    }

    static void Sounds(string dir)
    {
        var header = SoundTrack.Header(192000);
        Expect(header.Length == 44 && BitConverter.ToInt32(header, 4) == 192036 && BitConverter.ToInt32(header, 24) == 48000
            && BitConverter.ToInt32(header, 40) == 192000, "wav basligi");
        Expect(SoundTrack.Missing(48000, 1.05) == 0 && SoundTrack.Missing(0, 1) == 45600, "sessizlik doldurma");
        string one = Recorder.Mixing("v.mp4", new[] { "a.wav" }, new[] { 0.25 }, 4, "o.mp4");
        string two = Recorder.Mixing("v.mp4", new[] { "a.wav", "b.wav" }, new[] { 0.0, 0 }, 0, "o.mp4");
        Expect(one.Contains(" -ss 0.25 -i \"a.wav\"") && one.Contains("-map 0:v -map 1:a") && one.Contains(" -t 4 ")
            && two.Contains("[1:a][2:a]amix=inputs=2") && !two.Contains(" -t ") && !two.Contains(" -ss "), "ses karistirma komutu");
        Expect(Recorder.CaptureStart("  Duration: N/A, start: 1795679292.144457, bitrate: 3945 kb/s") == 1795679292.144457
            && Recorder.CaptureStart("  Duration: 00:00:02.00, start: 0.000000, bitrate: 1 kb/s") == 0, "yakalama ani");
        if (!Video.Available) return;
        string video = Path.Combine(dir, "sessiz.mp4"), tone = Path.Combine(dir, "ton.wav"), hum = Path.Combine(dir, "ugultu.wav");
        Ffmpeg("-f lavfi -i testsrc2=size=160x120:rate=30:duration=2 -c:v libx264 \"" + video + "\"");
        Ffmpeg("-f lavfi -i sine=duration=3:sample_rate=48000 -ac 2 -c:a pcm_s16le \"" + tone + "\"");
        Ffmpeg("-f lavfi -i sine=frequency=220:duration=2:sample_rate=48000 -ac 2 -c:a pcm_s16le \"" + hum + "\"");
        Recorder.AddSound(video, new[] { tone, hum });
        var made = Video.Probe(video);
        Expect(made.AudioCodec == "aac" && Math.Abs(made.Seconds - 2) < 0.2, "kayda ses eklenir");
    }

    static void FileTools(string dir)
    {
        // Copies: equal content is found whatever the names, a different byte late in a large file is not.
        string root = Path.Combine(dir, "kopyalar");
        Directory.CreateDirectory(Path.Combine(root, "alt"));
        var large = Enumerable.Range(0, 200000).Select(i => (byte)(i * 31)).ToArray();
        File.WriteAllBytes(Path.Combine(root, "a.bin"), large);
        File.WriteAllBytes(Path.Combine(root, "alt", "b.dat"), large);
        large[199000]++;
        File.WriteAllBytes(Path.Combine(root, "c.bin"), large);
        File.WriteAllText(Path.Combine(root, "x.txt"), "ayni");
        File.WriteAllText(Path.Combine(root, "alt", "y.txt"), "ayni");
        File.WriteAllText(Path.Combine(root, "bos1"), "");
        File.WriteAllText(Path.Combine(root, "bos2"), "");
        File.SetLastWriteTimeUtc(Path.Combine(root, "x.txt"), new DateTime(2020, 1, 1));
        var found = Duplicates.Find(new[] { root, Path.Combine(root, "alt") }, text => { }, () => false);
        Expect(found.Count == 2 && found[0].Files.Length == 2 && found[0].Size == 200000
            && found[1].Files[0].EndsWith("x.txt") && found[1].Files.Length == 2, "kopya bulma");
        var window = new DuplicatesWindow(new[] { root });
        window.List(found);
        string problem;
        Expect(window.Marked(out problem).Length == 0 && problem == null, "kopya isaretsiz");
        window.Sheet.Get<System.Windows.Controls.Button>("Extra").RaiseEvent(
            new System.Windows.RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        var marked = window.Marked(out problem);
        Expect(marked.Length == 2 && problem == null && !marked.Any(f => f.EndsWith("x.txt")), "fazlaliklar");
        window.Sheet.Window.Close();

        // Sorting: by kind, nothing overwritten, hidden files and shortcuts stay, and all of it can be undone.
        string box = Path.Combine(dir, "daginik");
        Directory.CreateDirectory(Path.Combine(box, "Görseller"));
        foreach (var name in new[] { "a.jpg", "b.PDF", "c.mp3", "d.qqq", "e", "kisayol.lnk", "gizli.txt" })
            File.WriteAllText(Path.Combine(box, name), name);
        File.WriteAllText(Path.Combine(box, "Görseller", "a.jpg"), "eski");
        File.SetAttributes(Path.Combine(box, "gizli.txt"), FileAttributes.Hidden);
        Func<string> listing = () => string.Join("|", Directory.GetFileSystemEntries(box, "*", SearchOption.AllDirectories)
            .Select(p => p.Substring(box.Length + 1)).OrderBy(p => p, StringComparer.Ordinal));
        string before = listing();
        var plan = Organizer.Plan(box, false);
        Expect(plan.Count == 5 && plan.All(p => p.Problem == null)
            && plan.Single(p => p.From.EndsWith("a.jpg")).To == Path.Combine(box, "Görseller", "a (2).jpg"), "duzenleme plani");
        var made = Organizer.Apply(plan);
        Expect(File.ReadAllText(Path.Combine(box, "Belgeler", "b.PDF")) == "b.PDF" && made.Count == 3
            && File.ReadAllText(Path.Combine(box, "Görseller", "a.jpg")) == "eski"
            && File.Exists(Path.Combine(box, "Diğer dosyalar", "e")) && File.Exists(Path.Combine(box, "kisayol.lnk")), "duzenleme");
        Organizer.Undo(plan, made);
        Expect(listing() == before, "duzenleme geri alma");
        File.SetLastWriteTime(Path.Combine(box, "c.mp3"), new DateTime(2024, 3, 9));
        Expect(Organizer.Plan(box, true).Single(p => p.From.EndsWith("c.mp3")).To == Path.Combine(box, "2024-03", "c.mp3"),
            "aya gore");
        File.WriteAllText(Path.Combine(box, "Belgeler"), "dosya");
        Expect(Organizer.Plan(box, false).Any(p => p.Problem != null), "klasor yerine dosya");
        new OrganizeWindow(box).Sheet.Window.Close();

        // Checksums against the published values for "abc".
        string abc = Path.Combine(dir, "abc.txt");
        File.WriteAllText(abc, "abc", new UTF8Encoding(false));
        var sum = Checksum.Of(abc, p => { }, () => false);
        Expect(sum.Sha256 == "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad"
            && sum.Sha1 == "a9993e364706816aba3e25717850c26c9cd0d89d" && sum.Md5 == "900150983cd24fb0d6963f7d28e17f72"
            && sum.Matches("  BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD  abc.txt") == "SHA-256"
            && sum.Matches("MD5: 900150983cd24fb0d6963f7d28e17f72") == "MD5" && sum.Matches("900150983cd24fb0") == null
            && sum.Matches("") == null, "dogrulama kodu");
        new ChecksumWindow(new[] { abc }).Sheet.Window.Close();
    }

    // A job can be paused, resumed, finished early and undone, and an undo leaves the folder as it was.
    static void Jobs(string dir)
    {
        string folder = Path.Combine(dir, "is"), inner = Path.Combine(folder, "ic");
        Directory.CreateDirectory(inner);
        var files = Enumerable.Range(0, 6).Select(i => Path.Combine(folder, "r" + i + ".png")).ToArray();
        for (int i = 0; i < files.Length; i++)
            using (var drawn = new Bitmap(120 + i, 80)) drawn.Save(files[i], System.Drawing.Imaging.ImageFormat.Png);
        for (int i = 0; i < 3; i++) File.WriteAllText(Path.Combine(inner, i + ".txt"), new string('a', 5000 + i));
        Func<string> listing = () => string.Join("|", Directory.GetFileSystemEntries(folder, "*", SearchOption.AllDirectories)
            .OrderBy(p => p, StringComparer.Ordinal).Select(p => p + (File.Exists(p) ? " " + new FileInfo(p).Length : "")));
        string before = listing();
        Func<int> made = () => Directory.GetFiles(folder, "*.jpg").Length;
        Func<string, int, Outcome> convert = (f, i) => Images.ConvertTo(f, ".jpg", () => true);
        Action<Job> wait = j =>
        {
            for (int i = 0; i < 500 && (j.State == JobState.Running || j.State == JobState.Undoing); i++)
                System.Threading.Thread.Sleep(20);
        };
        Job seen = null;
        var shown = Job.Show;
        Job.Show = j => seen = j;
        try
        {
            // Paused at the first file nothing is written; resumed it all gets done; undone afterwards.
            Outcome report = null;
            using (var paused = new System.Threading.ManualResetEvent(false))
            {
                var worker = new System.Threading.Thread(() => report = Job.Run("deneme", 6, () => Images.Batch(files, (f, i) =>
                {
                    if (i == 0) { Job.Current.Pause(); paused.Set(); }
                    return convert(f, i);
                }, null, null)));
                worker.SetApartmentState(System.Threading.ApartmentState.STA);
                worker.Start();
                paused.WaitOne(5000);
                System.Threading.Thread.Sleep(400);
                Expect(seen.State == JobState.Running && seen.Paused && seen.Done == 0 && made() == 0, "duraklat");
                var card = new HudCard(seen);
                card.Refresh();
                Expect(Buttons(card) == "Devam et,Bitir,Geri al", "kart duraklatilmis: " + Buttons(card));
                seen.Resume();
                card.Refresh();
                Expect(worker.Join(30000) && report.Saved == 6 && made() == 6, "devam");
                card.Refresh();
                Expect(seen.State == JobState.Done && seen.Fraction == 1 && seen.Bytes > 0 && Job.Undoable()[0] == seen
                    && Buttons(card) == "Klasörde göster,Geri al,Kapat" && !card.Expired, "bitti karti: " + Buttons(card));
                seen.Undo();
                wait(seen);
                card.Refresh();
                Expect(seen.State == JobState.Undone && listing() == before && !Job.Undoable().Contains(seen)
                    && Buttons(card) == "Kapat", "sonradan geri alma");
            }

            // Finishing early: the file in progress is completed, no other is started, and both stay.
            report = Job.Run("bitir", 6, () => Images.Batch(files, (f, i) =>
            {
                if (i == 1) Job.Current.Finish();
                return convert(f, i);
            }, null, null));
            Expect(report.Saved == 2 && made() == 2 && seen.Finishing, "bitir");
            seen.Undo();
            wait(seen);
            Expect(listing() == before, "bitirileni geri alma");

            // Undo while running, one file after another and side by side.
            foreach (int atOnce in new[] { 1, 3 })
            {
                report = Job.Run("yarida", 6, () => Images.Batch(files, (f, i) =>
                {
                    if (i == 3) Job.Current.Undo();
                    return convert(f, i);
                }, null, null, atOnce));
                Expect(report == null && seen.State == JobState.Undone && listing() == before, "calisirken geri alma " + atOnce);
            }

            // A file changed since is kept and reported; the undo can be tried again.
            report = Job.Run("degisen", 1, () => Images.Scale(files[0], 50));
            File.AppendAllText(report.File, "x");
            seen.Undo();
            wait(seen);
            Expect(seen.State == JobState.Done && seen.Problem != null && seen.CanUndo && File.Exists(report.File), "degisen kalir");
            File.Delete(report.File);

            // ZIP: finished early it is a sound archive with what went in; undone it is gone.
            var missed = new List<string>();
            report = Job.Run("zip", 1, () => Folders.Zip(new[] { inner }, "paket", CompressionLevel.Optimal,
                p => Job.Current.Finish(), () => false, missed));
            using (var archive = new ZipArchive(File.OpenRead(report.File)))
                Expect(archive.Entries.Count == 1 && archive.Entries[0].Length >= 5000 && report.Text.Contains("2 dosya eklenmeden"),
                    "zip bitir");
            seen.Undo();
            wait(seen);
            report = Job.Run("zip", 1, () => Folders.Zip(new[] { inner }, "paket", CompressionLevel.Optimal,
                p => Job.Current.Undo(), () => false, missed));
            Expect(report == null && listing() == before, "zip geri alma");

            // The window's own cancel gets through a pause.
            bool quit = false;
            report = Job.Run("kapat", 1, () =>
            {
                Job.Current.Pause();
                quit = true;
                Job.Check();
                return new Outcome { Text = "gecti" };
            }, () => quit);
            Expect(report != null && report.Text == "gecti", "pencere iptali");

            if (Pdf.Available)
            {
                string pdf = Path.Combine(folder, "s.pdf");
                MakePdf(pdf, 3);
                string with = listing();
                Job.Run("pdf", 1, () => Pdf.SplitEach(pdf));
                seen.Undo();
                wait(seen);
                Expect(seen.State == JobState.Undone && listing() == with, "pdf geri alma");
                File.Delete(pdf);
            }

            if (Video.Available)
            {
                string film = Path.Combine(folder, "v.mp4");
                var start = new System.Diagnostics.ProcessStartInfo(Images.Ffmpeg,
                    "-v error -f lavfi -i testsrc2=size=1280x720:rate=30 -t 20 -pix_fmt yuv420p \"" + film + "\"")
                { UseShellExecute = false, CreateNoWindow = true };
                using (var process = System.Diagnostics.Process.Start(start)) process.WaitForExit();
                string with = listing();
                double last = 0;
                using (var moving = new System.Threading.ManualResetEvent(false))
                {
                    report = new Outcome();
                    var worker = new System.Threading.Thread(() => report = Job.Run("video", 1,
                        () => Video.Run(new VideoJob { Crf = 18 }, film, "kucuk", p =>
                        {
                            last = p;
                            if (p > 0) { Job.Current = null; moving.Set(); }
                        }, () => false)));
                    worker.Start();
                    moving.WaitOne(30000);
                    var running = seen;
                    running.Pause();
                    System.Threading.Thread.Sleep(600); // what was already on its way arrives
                    double held = last;
                    System.Threading.Thread.Sleep(1200);
                    Expect(last == held && held < 1 && running.State == JobState.Running, "video duraklat " + held + " " + last);
                    running.Resume();
                    for (int i = 0; i < 200 && last == held; i++) System.Threading.Thread.Sleep(20);
                    Expect(last > held, "video devam");
                    running.Undo();
                    Expect(worker.Join(15000) && report == null && listing() == with, "video geri alma");
                }
                File.Delete(film);
            }

            // A recycled file comes back with its content.
            string gone = Path.Combine(folder, "donen-" + Guid.NewGuid().ToString("N") + ".txt");
            File.WriteAllText(gone, "geri gel");
            var restore = Duplicates.Recycle(gone);
            bool left = !File.Exists(gone);
            restore();
            Expect(left && File.ReadAllText(gone) == "geri gel", "geri donusumden donus");
            File.Delete(gone);
            Expect(listing() == before, "is klasoru");
        }
        finally
        {
            Job.ReleaseAll(); // a failed check must not leave a job paused: the test would never end
            Job.Show = shown;
        }
    }

    // The labels of a card's buttons.
    static string Buttons(HudCard card)
    {
        var row = (System.Windows.Controls.StackPanel)card.Root.FindName("Buttons");
        return string.Join(",", row.Children.OfType<System.Windows.Controls.Button>()
            .Select(b => System.Windows.Automation.AutomationProperties.GetName(b)));
    }

    // Work done side by side gives what work done one after another gave.
    static void Parallels(string dir)
    {
        bool same = true;
        foreach (int ways in new[] { 2, 3, 5, 9 })
            for (int edge = 10; edge <= 31; edge++)
            {
                int limit = edge;
                same &= Images.Lowest(10, 30, q => q >= limit, ways) == Math.Min(30, limit)
                    && Images.Highest(10, 30, q => q <= limit - 1, ways) == Math.Min(30, Math.Max(9, limit - 1));
            }
        Expect(same, "es zamanli arama");

        string folder = Path.Combine(dir, "toplu");
        Directory.CreateDirectory(folder);
        var files = new List<string>();
        for (int i = 0; i < 12; i++)
        {
            string file = Path.Combine(folder, "g" + i + ".png");
            using (var drawn = new Bitmap(300 + i, 200)) drawn.Save(file, System.Drawing.Imaging.ImageFormat.Png);
            files.Add(file);
        }
        files.Insert(3, Path.Combine(folder, "yok.png"));
        var threads = new System.Collections.Concurrent.ConcurrentDictionary<int, bool>();
        var report = Images.Batch(files.ToArray(), (f, i) =>
        {
            threads[System.Threading.Thread.CurrentThread.ManagedThreadId] = true;
            return Images.ConvertTo(f, ".jpg", () => true);
        }, null, null, 4);
        Expect(report.Saved == 12 && report.Failed == 1 && report.File == Path.Combine(folder, "g0.jpg") && threads.Count > 1
            && report.Text.Contains("yok.png") && Directory.GetFiles(folder, "*.jpg").Length == 12, "es zamanli toplu is");
        using (var bundle = new Bundle(folder, "hepsi"))
        {
            var packed = Images.Batch(files.Where(File.Exists).ToArray(), (f, i) =>
                Images.SaveEncoded(f, new byte[5000], ".bin", "ayni", false, bundle), null, null, 4);
            bundle.Finish(packed);
        }
        using (var archive = new ZipArchive(File.OpenRead(Path.Combine(folder, "hepsi.zip"))))
            Expect(archive.Entries.Count == 12 && archive.Entries.All(e => e.Length == 5000)
                && archive.Entries.Select(e => e.Name).Distinct().Count() == 12, "es zamanli arsiv");
        int stopped = 0;
        var cut = Images.Batch(files.ToArray(), (f, i) =>
        {
            System.Threading.Interlocked.Increment(ref stopped);
            return null;
        }, null, () => stopped >= 2, 4);
        Expect(cut.Saved == 0 && stopped < files.Count, "es zamanli iptal");
        Images.WarmUp();
        Expect(Images.Width(24, 16L << 30) == 8 && Images.Width(24, 1L << 30) == 2 && Images.Width(24, 100 << 20) == 1
            && Images.Width(4, 16L << 30) == 2 && Images.Width(1, 16L << 30) == 1, "es zamanli sayi");

        // A large PNG, with and without clear areas, reads back pixel for pixel.
        foreach (bool clear in new[] { false, true })
        {
            const int W = 1600, H = 1300; // above Images.LargePng
            var data = new byte[W * H * 4];
            var noise = new Random(11);
            noise.NextBytes(data);
            for (int i = 3; i < data.Length; i += 4) data[i] = clear && i % 28 == 3 ? (byte)(i % 251) : (byte)255;
            var source = System.Windows.Media.Imaging.BitmapSource.Create(W, H, 96, 96,
                System.Windows.Media.PixelFormats.Bgra32, null, data, W * 4);
            source.Freeze();
            var back = Images.Decode(Images.Encode(source, null, ".png", 100), ".png");
            var read = new byte[data.Length];
            new System.Windows.Media.Imaging.FormatConvertedBitmap(back, System.Windows.Media.PixelFormats.Bgra32, null, 0)
                .CopyPixels(read, W * 4, 0);
            Expect(back.PixelWidth == W && back.PixelHeight == H && read.SequenceEqual(data), "buyuk png " + clear);
        }
    }

    static void Keys()
    {
        int altS = Shortcuts.Alt << 16 | 'S';
        Expect(Shortcuts.Name(altS) == "Alt+S" && Shortcuts.Name((Shortcuts.Win | Shortcuts.Shift) << 16 | 'O') == "Win+Shift+O"
            && Shortcuts.Name(Shortcuts.Ctrl << 16 | '5') == "Ctrl+5" && Shortcuts.Name(0) == "", "tus adlari");
        var snap = Shortcuts.Snap;
        Expect(snap.Usual == altS && Shortcuts.Problem(snap, altS) == null && Shortcuts.Problem(snap, 0) == null
            && Shortcuts.Problem(snap, 'S') != null && Shortcuts.Problem(snap, Shortcuts.Shift << 16 | 'S') != null
            && Shortcuts.Problem(snap, Shortcuts.Alt << 16 | 0x20) != null
            && Shortcuts.Problem(snap, (Shortcuts.Ctrl | Shortcuts.Alt) << 16 | 'Q') != null
            && Shortcuts.Problem(snap, Shortcuts.ScreenWords.Usual) != null && Shortcuts.Problem(snap, 0x78) == null, "tus kurallari");
        Expect(snap.Code == altS, "tus varsayilan");
        snap.Code = 0;
        Expect(snap.Code == 0 && snap.Keys == "", "tus kapatma");
        snap.Code = altS;
        // An unlikely combination: registered once, refused the second time, free again after letting go.
        int rare = (Shortcuts.Ctrl | Shortcuts.Shift) << 16 | 0x86;
        using (var first = new Hotkey(rare, () => { }))
        using (var second = new Hotkey(rare, () => { }))
            Expect(first.Works && !second.Works, "tus kaydi");
        using (var again = new Hotkey(rare, () => { })) Expect(again.Works, "tus birakma");
    }

    static void Capture(string dir)
    {
        Rectangle bar;
        var monitor = new Rectangle(1920, 0, 2560, 1440);
        var buttons = Snip.Buttons(monitor, 1.5, out bar);
        var all = buttons.Values.ToArray();
        Expect(buttons.Count == 6 && monitor.Contains(bar) && all.All(bar.Contains)
            && all.SelectMany((a, i) => all.Skip(i + 1).Select(b => a.IntersectsWith(b))).All(x => !x)
            && Math.Abs((bar.Left - monitor.Left) - (monitor.Right - bar.Right)) <= 1, "arac cubugu");
        Expect(Recorder.Even(new Rectangle(-7, 3, 101, 55)) == new Rectangle(-7, 3, 100, 54), "cift kenar");
        string args = Recorder.Arguments(new Rectangle(-1920, 10, 640, 480), @"C:\a b\k.mp4");
        Expect(args.Contains("-offset_x -1920 -offset_y 10 -video_size 640x480 -i desktop") && args.EndsWith("\"C:\\a b\\k.mp4\""),
            "kayit komutu");
        using (var picture = new Bitmap(30, 20))
        {
            var one = Snip.Save(picture, dir, false);
            var two = Snip.Save(picture, dir, false);
            using (var saved = new Bitmap(one.File))
                Expect(saved.Width == 30 && saved.Height == 20 && one.File != two.File && File.Exists(two.File), "goruntu kaydi");
        }
    }

    static void Ffmpeg(string arguments)
    {
        using (var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Images.Ffmpeg,
            "-v error -y -nostdin " + arguments) { UseShellExecute = false, CreateNoWindow = true }))
            process.WaitForExit();
    }

    static void Videos(string dir)
    {
        var film = new VideoInfo { Seconds = 20, Width = 640, Height = 360, VideoCodec = "h264", AudioCodec = "aac" };
        var fast = new VideoJob { Task = VideoTask.Trim, Start = 5, End = 12 };
        var exact = new VideoJob { Task = VideoTask.Trim, Start = 5, Exact = true };
        string quick = Video.Arguments(fast, film, "a.mkv", "b.mkv", 0, "l");
        Expect(quick.Contains(" -ss 5 -i \"a.mkv\" -t 7 ") && quick.Contains(" -c copy") && fast.ExtensionFor("a.MKV") == ".mkv"
            && exact.ExtensionFor("a.mkv") == ".mp4" && Video.Arguments(exact, film, "a", "b", 0, "l").Contains("libx264")
            && Video.Span(fast, film) == 7 && Video.Span(exact, film) == 15, "kesme komutu");
        Expect(Video.List(new[] { @"C:\a\it's.mp4" }) == "file 'C:\\a\\it'\\''s.mp4'\n", "liste dosyasi");
        var silent = new VideoInfo { Seconds = 3, Width = 320, Height = 240, VideoCodec = "h264" };
        Expect(Video.Alike(new[] { "a.mp4", "b.MP4" }, new[] { film, film }) && !Video.Alike(new[] { "a.mp4", "b.mkv" },
            new[] { film, film }) && !Video.Alike(new[] { "a.mp4", "b.mp4" }, new[] { film, silent }), "benzer videolar");
        string joined = Video.Joining(new[] { "a", "b" }, new[] { film, silent }, "c.mp4");
        Expect(joined.Contains("anullsrc") && joined.Contains("concat=n=2:v=1:a=1[v][a]") && joined.Contains("[2:a:0]")
            && !Video.Joining(new[] { "a", "b" }, new[] { silent, silent }, "c.mp4").Contains("[a]"), "birlestirme komutu");
        Compressions(film);

        if (!Video.Available) return;
        // Real files: a part is cut out, and two unlike videos, one of them silent, become one.
        string a = Path.Combine(dir, "bir ç.mp4"), b = Path.Combine(dir, "iki.mp4");
        Ffmpeg("-f lavfi -i testsrc2=size=320x240:rate=30:duration=3 -f lavfi -i sine=duration=3 -c:v libx264 -g 15 -c:a aac "
            + "-shortest \"" + a + "\"");
        Ffmpeg("-f lavfi -i testsrc=size=200x120:rate=25:duration=2 -c:v libx264 \"" + b + "\"");
        var cut = Video.Run(new VideoJob { Task = VideoTask.Trim, Start = 1, End = 2, Exact = true }, a, "kesik", p => { },
            () => false);
        Expect(Math.Abs(Video.Probe(cut.File).Seconds - 1) < 0.2, "kesme");
        var copied = Video.Run(new VideoJob { Task = VideoTask.Trim, Start = 1, End = 2 }, a, "hizli", p => { }, () => false);
        Expect(copied.File != null && Video.Probe(copied.File).Seconds > 0.5, "hizli kesme");
        var same = Video.Merge(new[] { a, a }, "ayni", p => { }, () => false);
        Expect(Math.Abs(Video.Probe(same.File).Seconds - 6) < 0.4 && same.Text.Contains("kalite"), "kayipsiz birlestirme");
        var mixed = Video.Merge(new[] { a, b }, "karisik", p => { }, () => false);
        var made = Video.Probe(mixed.File);
        Expect(Math.Abs(made.Seconds - 5) < 0.4 && made.Width == 320 && made.Height == 240 && made.AudioCodec != null,
            "farkli videolari birlestirme");
        Expect(Tools.For(new[] { a }).Length == 5 && Tools.For(new[] { a, b }).Length == 5, "video menusu");
        var trim = new VideoWindow(new[] { a }, new VideoJob { Task = VideoTask.Trim }, false);
        Expect(trim.ReadJob() == null, "kesme penceresi");
        trim.Window.Close();
        var merge = new VideoWindow(new[] { a, b }, new VideoJob { Task = VideoTask.Merge }, false);
        Expect(merge.ReadJob() == null, "birlestirme penceresi");
        merge.Window.Close();
        RealCompressions(dir, a);
    }

    // The compression's commands for every encoder, the choice of encoder and the remembered settings.
    static void Compressions(VideoInfo film)
    {
        var listed = Encoders.Listed(" V....D libx264              libx264 H.264\r\n V..... h264_qsv             H.264 (Intel)\r\n"
            + " A....D aac                  AAC\r\n V..... = Video\r\n V....D hevc_nvenc           NVIDIA NVENC hevc encoder\n");
        Expect(listed.SetEquals(new[] { "libx264", "h264_qsv", "hevc_nvenc" }), "kodlayici listesi: " + string.Join(",", listed));
        var usable = new[] { "h264_nvenc", "hevc_qsv", "libx264", "libx265" };
        Expect(Encoders.Pick(VideoFormat.H265, true, usable) == "hevc_qsv" && Encoders.Pick(VideoFormat.H265, false, usable) == "libx265"
            && Encoders.Pick(VideoFormat.H264, true, usable) == "h264_nvenc" && Encoders.Pick(VideoFormat.H265, true, new[] { "libx264" }) == "libx264"
            && Encoders.Pick(VideoFormat.H264, true, new string[0]) == "libx264", "kodlayici secimi");
        Expect(Encoders.IsHardware("h264_amf") && !Encoders.IsHardware("libx265") && Encoders.FormatOf("hevc_qsv") == VideoFormat.H265
            && Encoders.FormatOf("h264_nvenc") == VideoFormat.H264 && Encoders.AtOnce("hevc_nvenc") == 2 && Encoders.AtOnce("libx264") == 1
            && Encoders.Vendor("h264_qsv") == "Intel Quick Sync" && Encoders.Vendor("libx264") == "İşlemci", "kodlayici bilgileri");

        Func<string, int, VideoJob> job = (encoder, target) => new VideoJob { Task = VideoTask.Compress, Encoder = encoder, TargetMb = target };
        Func<string, int, int, string> command = (encoder, target, pass) => Video.Arguments(job(encoder, target), film, "a", "b", pass, "l");
        string x264 = command("libx264", 0, 0), x265 = command("libx265", 0, 0), nvenc = command("hevc_nvenc", 0, 0);
        string qsv = command("h264_qsv", 0, 0), amf = command("h264_amf", 0, 0);
        Expect(x264.Contains("-c:v libx264 -preset medium") && x264.Contains(" -crf 28") && x264.Contains("yuv420p")
            && !x264.Contains("hwaccel") && x264.Contains(" -c:a copy"), "x264 komutu: " + x264);
        Expect(x265.Contains("-c:v libx265") && x265.Contains(" -crf 33") && x265.Contains("-tag:v hvc1"), "x265 komutu: " + x265);
        Expect(nvenc.Contains("-hwaccel auto -i \"a\"") && nvenc.Contains("-preset p5 -tune hq") && nvenc.Contains("-rc vbr -cq 31 -b:v 0")
            && nvenc.Contains("-pix_fmt nv12") && nvenc.Contains("hvc1"), "nvenc komutu: " + nvenc);
        // When the card cannot read the video, it still encodes, and the processor reads.
        string cardOnly = Video.Arguments(job("hevc_nvenc", 0), film, "a", "b", 0, "l", "hevc_nvenc", false);
        Expect(!cardOnly.Contains("hwaccel") && cardOnly.Contains("-c:v hevc_nvenc"), "kart yalniz kodlar: " + cardOnly);
        Expect(qsv.Contains("-c:v h264_qsv -preset medium") && qsv.Contains("-global_quality 29"), "qsv komutu: " + qsv);
        Expect(amf.Contains("-quality balanced") && amf.Contains("-rc cqp -qp_i 30 -qp_p 30 -qp_b 32"), "amf komutu: " + amf);
        // A size target: x264 in two passes, the others in one with a capped rate; AAC is then encoded to fit.
        Expect(Video.TwoPasses(job("libx264", 5), "libx264") && !Video.TwoPasses(job("libx265", 5), "libx265")
            && !Video.TwoPasses(job("h264_nvenc", 5), "h264_nvenc") && !Video.TwoPasses(job("libx264", 0), "libx264"), "iki gecis");
        string aimed = command("hevc_nvenc", 5, 0), aimedSoft = command("libx265", 5, 0);
        Expect(aimed.Contains("-rc vbr -b:v ") && !aimed.Contains("-pass") && aimed.Contains("-c:a aac") && !aimedSoft.Contains("-pass")
            && aimedSoft.Contains("-maxrate") && command("h264_amf", 5, 0).Contains("-rc vbr_peak"), "hedef boyut komutu: " + aimed);
        Expect(Video.Arguments(new VideoJob { Task = VideoTask.Compress, Speed = VideoSpeed.Fast }, film, "a", "b", 0, "l")
            .Contains("libx264 -preset veryfast") && Encoders.Settings("libx265", VideoSpeed.Slow).Contains("-preset medium"), "hiz ayari");
        Expect(Video.AtOnce(job("h264_qsv", 0)) == 2 && Video.AtOnce(job("libx264", 0)) == 1
            && Video.AtOnce(new VideoJob { Task = VideoTask.Gif, Encoder = "h264_qsv" }) == 1, "ayni anda");

        // The choices of the window are kept for the next time; a folder that has gone is forgotten.
        Video.Remember(new VideoJob { Format = VideoFormat.H265, Speed = VideoSpeed.Slow, Hardware = false, Folder = Path.GetTempPath() });
        var kept = Video.Compressing(23, 720);
        Expect(kept.Format == VideoFormat.H265 && kept.Speed == VideoSpeed.Slow && !kept.Hardware && kept.Folder == Path.GetTempPath()
            && kept.Crf == 23 && kept.ShortSide == 720 && kept.Task == VideoTask.Compress, "hatirlanan ayarlar");
        Video.Remember(new VideoJob { Folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")) });
        Expect(Video.Compressing(28, 0).Folder == null && Video.Compressing(28, 0).Hardware, "silinen klasor");
        Video.Remember(new VideoJob());
        Expect(Video.Patterns.StartsWith("*.mp4;*.mkv;") && Video.IsVideo(Path.Combine(Path.GetTempPath(), "yok.mp4")) == false,
            "video turleri");
    }

    // Real compressions: into another folder, with H.265 when this FFmpeg has it, and with a card encoder that
    // cannot work, which the processor then takes over.
    static void RealCompressions(string dir, string clip)
    {
        string source = Path.Combine(dir, "buyuk ş.mp4"), elsewhere = Path.Combine(dir, "baska klasor");
        Directory.CreateDirectory(elsewhere);
        Ffmpeg("-f lavfi -i testsrc2=size=640x360:rate=30:duration=3 -f lavfi -i sine=duration=3 -c:v libx264 -crf 8 -c:a aac "
            + "-shortest \"" + source + "\"");
        long before = new FileInfo(source).Length;
        var moved = Video.Run(new VideoJob { Task = VideoTask.Compress, Encoder = "libx264", Folder = elsewhere, Speed = VideoSpeed.Fast },
            source, "kucuk", p => { }, () => false);
        Expect(moved.File == Path.Combine(elsewhere, "kucuk.mp4") && moved.Bytes < before && File.Exists(source)
            && new FileInfo(source).Length == before && Video.Probe(moved.File).AudioCodec == "aac", "baska klasore sikistirma");
        // A name that is taken gets a number: nothing is overwritten.
        var again = Video.Run(new VideoJob { Task = VideoTask.Compress, Encoder = "libx264", Folder = elsewhere, Speed = VideoSpeed.Fast },
            source, "kucuk", p => { }, () => false);
        Expect(again.File == Path.Combine(elsewhere, "kucuk (2).mp4"), "ayni ad: " + again.File);
        var saved = Video.Run(new VideoJob { Task = VideoTask.Compress, Encoder = "h264_olmayan", Speed = VideoSpeed.Fast },
            source, "yedek", p => { }, () => false);
        Expect(saved.File != null && saved.Text.Contains("işlemciyle") && Video.Probe(saved.File).VideoCodec == "h264", "islemciye donus: "
            + saved.Text);
        if (Encoders.Working.Contains("libx265"))
        {
            var hevc = Video.Run(new VideoJob { Task = VideoTask.Compress, Encoder = "libx265", Format = VideoFormat.H265,
                Speed = VideoSpeed.Fast, TargetMb = 1 }, source, "hevc", p => { }, () => false);
            Expect(hevc.File == null && hevc.Text.Contains("altında") || hevc.File != null && Video.Probe(hevc.File).VideoCodec == "hevc",
                "h265 sikistirma: " + hevc.Text);
        }
        Expect(!Directory.GetFiles(dir).Concat(Directory.GetFiles(elsewhere)).Any(f => Path.GetFileName(f).StartsWith("~aio-")),
            "yarim dosya kalmadi");
        // Two videos side by side, as with a graphics card, through the same batch as the window's.
        var both = Images.Batch(new[] { source, clip }, (path, i) => Video.Run(new VideoJob { Task = VideoTask.Compress,
            Encoder = "libx264", Folder = elsewhere, Speed = VideoSpeed.Fast, Crf = 35 }, path, "ikili" + i, p => { }, () => false),
            null, () => false, 2);
        Expect(both.Failed == 0 && File.Exists(Path.Combine(elsewhere, "ikili0.mp4")), "yan yana: " + both.Text);
        var window = new VideoWindow(new[] { source, clip }, Video.Compressing(28, 0), false);
        Expect(window.ReadJob() == null, "sikistirma penceresi");
        window.Window.Close();
    }

    // The smallest honest PDF: blank pages and a correct table of where its parts begin.
    static void MakePdf(string path, int pages)
    {
        var parts = new List<string> { "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Count " + pages + " /Kids [" + string.Join(" ", Enumerable.Range(3, pages).Select(i => i + " 0 R"))
                + "] >>" };
        parts.AddRange(Enumerable.Repeat("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 200 300] >>", pages));
        var text = new StringBuilder("%PDF-1.4\n");
        var at = new List<int>();
        for (int i = 0; i < parts.Count; i++)
        {
            at.Add(text.Length);
            text.Append((i + 1) + " 0 obj\n" + parts[i] + "\nendobj\n");
        }
        int table = text.Length;
        text.Append("xref\n0 " + (parts.Count + 1) + "\n0000000000 65535 f \n");
        foreach (var offset in at) text.Append(offset.ToString("0000000000") + " 00000 n \n");
        text.Append("trailer\n<< /Size " + (parts.Count + 1) + " /Root 1 0 R >>\nstartxref\n" + table + "\n%%EOF\n");
        File.WriteAllText(path, text.ToString(), Encoding.ASCII);
    }

    static void Pdfs(string dir)
    {
        Expect(Pdf.Range("1-3, 5", 5) == "1-3,5" && Pdf.Range("3-1", 3) == "3-1" && Pdf.Range("0", 3) == null
            && Pdf.Range("4", 3) == null && Pdf.Range("1;2", 3) == null && Pdf.Range("", 3) == null
            && Pdf.Range("1 --", 3) == null, "sayfa araligi");
        string one = Path.Combine(dir, "bir ğ.pdf"), two = Path.Combine(dir, "iki.pdf");
        MakePdf(one, 3);
        MakePdf(two, 1);
        var document = Pdf.Open(one);
        var page = Pdf.Render(document, 0, 100);
        Expect(document.PageCount == 3 && page.PixelWidth == 100 && page.PixelHeight == 150, "pdf goruntuleme");
        if (!Pdf.Available) return;
        var merged = Pdf.Merge(new[] { one, two }, "hepsi");
        Expect(Pdf.Pages(merged.File) == 4, "pdf birlestirme");
        var again = Pdf.Merge(new[] { one, two }, "hepsi");
        Expect(again.File != merged.File, "pdf ad cakismasi");
        Expect(Pdf.Pages(Pdf.Extract(one, "2-3", "parca").File) == 2, "pdf sayfa alma");
        var split = Pdf.SplitEach(one);
        Expect(Directory.GetFiles(Path.GetDirectoryName(split.File), "*.pdf").Length == 3, "pdf tek tek");
        string bad = Path.Combine(dir, "bozuk.pdf");
        File.WriteAllText(bad, "pdf degil");
        try
        {
            Pdf.Merge(new[] { bad, one }, "olmaz");
            Expect(false, "bozuk pdf");
        }
        catch (IOException) { Expect(!File.Exists(Path.Combine(dir, "olmaz.pdf")), "yarim pdf silinir"); }
        Expect(Tools.For(new[] { one, two }).Length == 6 && Tools.For(new[] { one }).Length == 7, "pdf menusu");
        new PdfWindow(new[] { one }).Window.Close();
        new PdfWindow(new[] { one, two }).Window.Close();
    }

    static void Tables()
    {
        var rows = new[] { new[] { "a;b", "=1" }, new[] { "de \"x\"", "-5" } };
        Expect(TableText.Csv(rows, ";") == "\"a;b\";'=1\r\n\"de \"\"x\"\"\";-5", "csv");
        Expect(TableWindow.Without(rows, 0).All(r => r.Length == 1) && TableWindow.Without(rows, 0)[1][0] == "-5", "sutun silme");
        var picture = System.Windows.Media.Imaging.BitmapSource.Create(1, 1, 96, 96,
            System.Windows.Media.PixelFormats.Bgra32, null, new byte[4], 4);
        var window = new TableWindow(rows, picture);
        Expect(TableText.Tsv(window.Rows()) == TableText.Tsv(rows), "tablo penceresi");
        window.Window.Close();
    }

    static void Previews(string dir)
    {
        Func<string, byte[], string> file = (name, data) =>
        {
            string path = Path.Combine(dir, name);
            File.WriteAllBytes(path, data);
            return path;
        };
        string text = file("not.txt", Encoding.UTF8.GetBytes("çğ ışık"));
        string old = file("eski.txt", Encoding.Default.GetBytes("é"));
        string unknown = file("ayar.xyz", Encoding.ASCII.GetBytes("a=1"));
        string binary = file("veri.bin", new byte[] { 1, 0, 2 });
        string longer = file("uzun.log", Encoding.UTF8.GetBytes(new string('ş', 150 * 1024)));
        Expect(Preview.Of(dir) == ItemKind.Folder && Preview.Of(text) == ItemKind.Text && Preview.Of(unknown) == ItemKind.Text
            && Preview.Of(binary) == ItemKind.Other && Preview.Of(file("a.pdf", new byte[1])) == ItemKind.Pdf, "tur secimi");
        string cut = Preview.ReadText(longer);
        Expect(Preview.ReadText(text) == "çğ ışık" && Preview.ReadText(old) == "é" && cut.StartsWith("şşş") && !cut.Contains("�")
            && cut.Length < 110 * 1024, "metin okuma");
        string docx = Path.Combine(dir, "b.docx");
        using (var archive = new ZipArchive(File.Create(docx), ZipArchiveMode.Create))
        using (var writer = new StreamWriter(archive.CreateEntry("word/document.xml").Open(), new UTF8Encoding(false)))
            writer.Write("<w:document xmlns:w=\"x\"><w:body><w:p><w:r><w:t>Merhaba</w:t></w:r><w:r><w:tab/><w:t>dünya</w:t></w:r>"
                + "</w:p><w:p/><w:p><w:r><w:t>son</w:t></w:r></w:p></w:body></w:document>");
        Expect(Preview.ReadDocument(docx) == "Merhaba\tdünya\n\nson\n", "belge okuma");
        Expect(Preview.ReadArchive(docx).StartsWith("word/document.xml"), "arsiv listesi");
        new Preview(new[] { text, binary }).Window.Close();
    }
}
