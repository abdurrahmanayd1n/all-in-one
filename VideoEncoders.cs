// Which video encoders FFmpeg can really use on this PC: the graphics card's (NVIDIA, Intel, AMD) first and the
// processor's as the fallback. FFmpeg lists every encoder it was built with, also those for cards the PC does not
// have, so each listed card encoder is tried once on a fraction of a second of black.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

enum VideoFormat { H264, H265 }

enum VideoSpeed { Fast, Balanced, Slow } // Slow: a little better and smaller for the same quality setting, much slower

static class Encoders
{
    // In order of preference; the processor's last.
    static readonly string[] Avc = { "h264_nvenc", "h264_qsv", "h264_amf", "libx264" };
    static readonly string[] Hevc = { "hevc_nvenc", "hevc_qsv", "hevc_amf", "libx265" };

    static readonly object turn = new object();
    static string[] working; // null: not looked at yet

    public static string[] Candidates(VideoFormat format) { return format == VideoFormat.H265 ? Hevc : Avc; }

    public static string Software(VideoFormat format) { return format == VideoFormat.H265 ? "libx265" : "libx264"; }

    public static bool IsHardware(string encoder) { return encoder != null && !encoder.StartsWith("lib"); }

    public static VideoFormat FormatOf(string encoder)
    {
        return encoder != null && (encoder.StartsWith("hevc") || encoder == "libx265") ? VideoFormat.H265 : VideoFormat.H264;
    }

    // Who does the work, for the window and the result.
    public static string Vendor(string encoder)
    {
        if (encoder == null) return Lang.T("İşlemci");
        return encoder.EndsWith("_nvenc") ? "NVIDIA NVENC" : encoder.EndsWith("_qsv") ? "Intel Quick Sync"
            : encoder.EndsWith("_amf") ? "AMD AMF" : Lang.T("İşlemci");
    }

    // The encoder names in what "ffmpeg -encoders" prints.
    public static HashSet<string> Listed(string text)
    {
        var names = new HashSet<string>();
        foreach (var line in (text ?? "").Split('\n'))
        {
            var parts = line.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && parts[0].Length == 6 && parts[0][0] == 'V' && parts[1] != "=") names.Add(parts[1]);
        }
        return names;
    }

    // The first usable one: the card's when allowed, otherwise the processor's. H.264 on the processor is the last
    // resort, as every FFmpeg build that encodes video has it.
    public static string Pick(VideoFormat format, bool hardware, ICollection<string> usable)
    {
        foreach (var name in Candidates(format))
            if ((hardware || !IsHardware(name)) && usable.Contains(name)) return name;
        return "libx264";
    }

    public static bool Known { get { return working != null; } }

    // Looked at once per run of the app; the first call waits for the trial encodes, a few seconds at most.
    public static string[] Working
    {
        get
        {
            lock (turn)
            {
                if (working == null) working = Detect();
                return working;
            }
        }
    }

    static string[] Detect()
    {
        if (Images.Ffmpeg == null) return new string[0];
        var listed = Listed(Run("-hide_banner -encoders", 15000));
        return Avc.Concat(Hevc).Where(listed.Contains).Where(name => !IsHardware(name) || Run(Trial(name), 20000) != null).ToArray();
    }

    // A fifth of a second of black: enough for the driver to say whether the card can encode.
    public static string Trial(string encoder)
    {
        return "-hide_banner -nostdin -v error -f lavfi -i color=c=black:s=640x360:r=30:d=0.2 -pix_fmt nv12 -c:v " + encoder
            + " -f null -";
    }

    // What FFmpeg printed, or null when it failed or did not end in time.
    static string Run(string arguments, int wait)
    {
        try
        {
            var start = new ProcessStartInfo(Images.Ffmpeg, arguments)
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
            };
            using (var process = Process.Start(start))
            {
                var output = process.StandardOutput.ReadToEndAsync();
                var errors = process.StandardError.ReadToEndAsync();
                if (!process.WaitForExit(wait))
                {
                    try { process.Kill(); }
                    catch (InvalidOperationException) { } // it ended in the same instant
                    return null;
                }
                process.WaitForExit();
                errors.Wait();
                return process.ExitCode == 0 ? output.Result : null;
            }
        }
        catch (Exception e)
        {
            Log.Info("kodlayıcı denemesi: " + e.Message);
            return null;
        }
    }

    // The encoder and how hard it works. HEVC is tagged so that Windows and Apple players open it in MP4.
    public static string Settings(string encoder, VideoSpeed speed)
    {
        int s = (int)speed;
        string a = " -c:v " + encoder;
        if (encoder == "libx264") a += " -preset " + new[] { "veryfast", "medium", "slow" }[s];
        else if (encoder == "libx265") a += " -preset " + new[] { "veryfast", "fast", "medium" }[s] + " -x265-params log-level=error";
        else if (encoder.EndsWith("_nvenc")) a += " -preset " + new[] { "p2", "p5", "p7" }[s] + " -tune hq";
        else if (encoder.EndsWith("_qsv")) a += " -preset " + new[] { "veryfast", "medium", "veryslow" }[s];
        else if (encoder.EndsWith("_amf")) a += " -quality " + new[] { "speed", "balanced", "quality" }[s];
        if (FormatOf(encoder) == VideoFormat.H265) a += " -tag:v hvc1";
        return a;
    }

    // A steady quality, given on x264's CRF scale (lower: better and bigger). The other encoders count differently:
    // x265 reaches x264's look about 5 steps higher, and the cards need a little more to come out as small.
    public static string Constant(string encoder, int crf)
    {
        bool hevc = FormatOf(encoder) == VideoFormat.H265;
        if (encoder == "libx264") return " -crf " + crf;
        if (encoder == "libx265") return " -crf " + (crf + 5);
        if (encoder.EndsWith("_nvenc")) return " -rc vbr -cq " + Math.Min(51, crf + (hevc ? 3 : 1)) + " -b:v 0";
        if (encoder.EndsWith("_qsv")) return " -global_quality " + Math.Min(51, crf + (hevc ? 3 : 1));
        int q = Math.Min(51, crf + (hevc ? 4 : 2));
        return " -rc cqp -qp_i " + q + " -qp_p " + q + (hevc ? "" : " -qp_b " + Math.Min(51, q + 2));
    }

    // An average bit rate, kbit/s, capped so that the file keeps to its size.
    public static string Rate(string encoder, int kbit)
    {
        string caps = " -b:v " + kbit + "k -maxrate " + kbit + "k -bufsize " + 2 * kbit + "k";
        if (encoder.EndsWith("_nvenc")) return " -rc vbr" + caps;
        if (encoder.EndsWith("_amf")) return " -rc vbr_peak" + caps;
        return caps;
    }

    // The cards all take NV12; the processor's encoders get the common 8-bit form that every player shows.
    public static string Pixels(string encoder) { return IsHardware(encoder) ? "nv12" : "yuv420p"; }

    // Videos encoded side by side: two keep a card busy while the processor reads the next frames; a processor
    // encoder already uses every core.
    public static int AtOnce(string encoder) { return IsHardware(encoder) ? 2 : 1; }
}
