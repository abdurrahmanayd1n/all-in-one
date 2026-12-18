// A throwaway harness, only on a test branch: runs Poclit's real compression code (Video.cs, VideoEncoders.cs) on
// the videos given on the command line and prints size, time and SSIM for each setting.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

static partial class Lang { public static string T(string s) { return s; } }
static class Log { public static void Info(string s) { Console.WriteLine("    [bilgi] " + s.Split('\n')[0]); } }
class Outcome { public string File, Text; public long Bytes; }
static class Naming { public static string Problem(string n) { return null; } }
static class Prefs
{
    public static int Number(string n, int f) { return f; }
    public static void SetNumber(string n, int v) { }
    public static string Text(string n, string f) { return f; }
    public static void SetText(string n, string v) { }
}
class Job
{
    [ThreadStatic] public static Job Current;
    public bool Undoing;
    public static void Check() { }
    public void Pace(Process p) { }
    public void Part(double p) { }
    public static void Wrote(string f) { }
}
static class Images
{
    public static readonly string Ffmpeg = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';')
        .Select(d => d.Trim().Trim('"')).Where(d => d.Length > 2 && d[1] == ':')
        .Select(d => Path.Combine(d, "ffmpeg.exe")).FirstOrDefault(File.Exists);
    public static System.Windows.Media.Imaging.BitmapSource Decode(byte[] b, string e) { return null; }
    public static string Size(long b) { return (b / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture) + " MB"; }
    public static string Difference(long a, long b) { return "%" + (100 - b * 100 / Math.Max(1, a)); }
}

static class Deneme
{
    static string Mb(long b) { return (b / 1048576.0).ToString("0.00", CultureInfo.InvariantCulture); }

    // SSIM of the result against the original, the result scaled back to the original's size.
    static string Ssim(string made, string original, VideoInfo info)
    {
        var start = new ProcessStartInfo(Images.Ffmpeg, "-hide_banner -nostdin -i \"" + made + "\" -i \"" + original
            + "\" -lavfi \"[0:v]scale=" + info.Width + ":" + info.Height + ":flags=bicubic,format=yuv420p[a];[1:v]format=yuv420p[b];[a][b]ssim\" -f null -")
        { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true, RedirectStandardOutput = true };
        using (var p = Process.Start(start))
        {
            var o = p.StandardOutput.ReadToEndAsync();
            string err = p.StandardError.ReadToEnd();
            p.WaitForExit();
            int at = err.LastIndexOf("All:");
            return at < 0 ? "?" : err.Substring(at + 4).Split(' ')[0];
        }
    }

    static void Frame(string video, double at, string png)
    {
        var start = new ProcessStartInfo(Images.Ffmpeg, "-hide_banner -nostdin -v error -y -ss " + at.ToString(CultureInfo.InvariantCulture)
            + " -i \"" + video + "\" -frames:v 1 \"" + png + "\"") { UseShellExecute = false, CreateNoWindow = true };
        using (var p = Process.Start(start)) p.WaitForExit();
    }

    static int Main(string[] args)
    {
        string outDir = args[0];
        Directory.CreateDirectory(outDir);
        Console.WriteLine("FFmpeg: " + Images.Ffmpeg + " · çekirdek: " + Environment.ProcessorCount);
        Console.WriteLine("Çalışan kodlayıcılar: " + string.Join(", ", Encoders.Working));
        var table = new StringBuilder("| Video | Ayar | Kodlayıcı | Önce MB | Sonra MB | Kazanç | Süre sn | Hız (x gerçek zaman) | SSIM | Not |\n|---|---|---|---|---|---|---|---|---|---|\n");
        int problems = 0;
        foreach (string input in args.Skip(1))
        {
            var info = Video.Probe(input);
            long before = new FileInfo(input).Length;
            string short_ = Path.GetFileNameWithoutExtension(input);
            Console.WriteLine("\n== " + Path.GetFileName(input) + ": " + info.Describe + " · " + Mb(before) + " MB");
            var settings = new List<Tuple<string, VideoJob>>
            {
                Tuple.Create("H.264 Dengeli (varsayılan)", new VideoJob { Task = VideoTask.Compress, Crf = 28, Encoder = "libx264" }),
                Tuple.Create("H.264 Hızlı", new VideoJob { Task = VideoTask.Compress, Crf = 28, Encoder = "libx264", Speed = VideoSpeed.Fast }),
                Tuple.Create("H.264 En küçük", new VideoJob { Task = VideoTask.Compress, Crf = 28, Encoder = "libx264", Speed = VideoSpeed.Small }),
                Tuple.Create("H.265 Dengeli", new VideoJob { Task = VideoTask.Compress, Crf = 28, Encoder = "libx265", Format = VideoFormat.H265 }),
                Tuple.Create("H.264 Dengeli 720p", new VideoJob { Task = VideoTask.Compress, Crf = 28, Encoder = "libx264", ShortSide = 720 }),
                Tuple.Create("Hedef: yarı boyut", new VideoJob { Task = VideoTask.Compress, Encoder = "libx264",
                    TargetMb = (int)Math.Max(1, before / 2 / 1048576) }),
                Tuple.Create("Kart yok, işlemciye dönüş", new VideoJob { Task = VideoTask.Compress, Crf = 28, Encoder = "h264_nvenc", Speed = VideoSpeed.Fast })
            };
            foreach (var setting in settings)
            {
                var job = setting.Item2;
                job.Folder = outDir;
                var clock = Stopwatch.StartNew();
                Outcome result;
                try { result = Video.Run(job, input, short_ + " - " + setting.Item1.Replace(":", ""), p => { }, () => false); }
                catch (Exception e)
                {
                    problems++;
                    Console.WriteLine("  HATA " + setting.Item1 + ": " + e.Message.Split('\n')[0]);
                    table.Append("| " + short_ + " | " + setting.Item1 + " | " + job.Encoder + " | " + Mb(before) + " | - | - | - | - | - | HATA: "
                        + e.Message.Split('\n')[0].Replace("|", "/") + " |\n");
                    continue;
                }
                double seconds = clock.Elapsed.TotalSeconds;
                string note = result.Text.Replace("\n", " · ").Replace("|", "/");
                if (result.File == null)
                {
                    Console.WriteLine("  " + setting.Item1 + ": kaydedilmedi · " + note);
                    table.Append("| " + short_ + " | " + setting.Item1 + " | " + job.Encoder + " | " + Mb(before) + " | - | - | "
                        + seconds.ToString("0.0", CultureInfo.InvariantCulture) + " | - | - | " + note + " |\n");
                    continue;
                }
                long after = new FileInfo(result.File).Length;
                var made = Video.Probe(result.File);
                string ssim = Ssim(result.File, input, info);
                bool lengthOk = Math.Abs(made.Seconds - info.Seconds) < 0.5;
                if (!lengthOk) problems++;
                string speed = (info.Seconds / seconds).ToString("0.0", CultureInfo.InvariantCulture);
                Console.WriteLine("  " + setting.Item1 + ": " + Mb(after) + " MB, %" + (100 - after * 100 / before) + ", " + seconds.ToString("0.0")
                    + " sn, SSIM " + ssim + ", " + made.Describe + (lengthOk ? "" : " · SÜRE FARKLI"));
                table.Append("| " + short_ + " | " + setting.Item1 + " | " + made.VideoCodec + " | " + Mb(before) + " | " + Mb(after) + " | %"
                    + (100 - after * 100 / before) + " | " + seconds.ToString("0.0", CultureInfo.InvariantCulture) + " | " + speed + " | " + ssim
                    + " | " + made.Width + "x" + made.Height + (made.AudioCodec == null ? ", sessiz" : ", ses " + made.AudioCodec)
                    + (lengthOk ? "" : ", SÜRE FARKLI") + (note.Contains("işlemciyle") ? ", karttan işlemciye döndü" : "") + " |\n");
                if (setting.Item1.StartsWith("H.264 Dengeli (")) 
                {
                    Frame(input, info.Seconds / 2, Path.Combine(outDir, short_ + " - asil.png"));
                    Frame(result.File, info.Seconds / 2, Path.Combine(outDir, short_ + " - sikistirilmis.png"));
                }
            }
        }
        File.WriteAllText(Path.Combine(outDir, "rapor.md"), table.ToString(), new UTF8Encoding(false));
        Console.WriteLine("\n" + table);
        return problems == 0 ? 0 : 1;
    }
}
