// A file operation that can be followed, paused, finished early and undone. The work asks the job of its own
// thread whether to go on, and tells it what it made; undo takes that back, the newest first.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Path = System.IO.Path;

enum JobState { Running, Done, Undoing, Undone }

class Job
{
    const int Kept = 10; // operations that can still be undone from the tray icon

    [ThreadStatic] public static Job Current; // the job this thread works for; null: none
    // Set by the running app: puts the job's card on the screen.
    public static Action<Job> Show = job => { };
    static readonly List<Job> all = new List<Job>(); // running or undoable, the newest last

    public readonly string Title;
    public readonly DateTime Began = DateTime.Now;
    public volatile int Total; // files; 1: a single piece of work
    public Outcome Result;
    public string Error, Problem; // Problem: what could not be undone
    // The window that started the work can cancel it too; a pause must not stand in its way.
    public Func<bool> Quit = () => false;
    // Told after an undo, on the thread that did it; null: everything is as it was.
    public Action<string> Reverted = problem => { };

    readonly object sync = new object();
    readonly Stopwatch clock = Stopwatch.StartNew(); // stands still while paused
    readonly List<Action> steps = new List<Action>();
    volatile bool paused, finishing, undoing;
    volatile JobState state;
    int done;
    long bytes;
    double part, measured = -1;

    Job(string title, int total)
    {
        Title = title;
        Total = total;
    }

    public JobState State { get { return state; } }
    public bool Paused { get { return paused; } }
    public bool Finishing { get { return finishing; } }
    public bool Undoing { get { return undoing; } } // asked for while the work was still running
    public bool Stopping { get { return finishing || undoing; } }
    public int Done { get { return done; } }
    public long Bytes { get { return Interlocked.Read(ref bytes); } }
    public TimeSpan Elapsed { get { return clock.Elapsed; } }

    public bool CanUndo
    {
        get { lock (sync) return state == JobState.Running ? !undoing : state == JobState.Done && steps.Count > 0; }
    }

    // How far it is, 0 to 1.
    public double Fraction
    {
        get
        {
            double value = measured >= 0 ? measured : (done + part) / Math.Max(1, Total);
            return Math.Max(0, Math.Min(1, value));
        }
    }

    // Seconds still to go; null while there is too little to judge by.
    public double? Remaining
    {
        get
        {
            double passed = clock.Elapsed.TotalSeconds, at = Fraction;
            return passed < 2 || at < 0.03 || paused ? (double?)null : passed * (1 - at) / at;
        }
    }

    public static Job Begin(string title, int total)
    {
        var job = new Job(title, total);
        lock (all) all.Add(job);
        Show(job);
        return job;
    }

    // Runs the work as a job of this thread. Null when it was undone meanwhile.
    public static Outcome Run(string title, int total, Func<Outcome> work, Func<bool> quit = null)
    {
        var job = Begin(title, total);
        if (quit != null) job.Quit = quit;
        var outer = Current;
        Current = job;
        Outcome outcome = null;
        string error = null;
        try { outcome = work(); }
        catch (OperationCanceledException)
        {
            if (!job.undoing)
            {
                error = Lang.T("İptal edildi");
                throw;
            }
        }
        catch (Exception e)
        {
            error = e.Message;
            if (!job.undoing) throw;
            Log.Error("geri alınan işlem: " + title, e);
        }
        finally
        {
            Current = outer;
            job.End(outcome, error);
        }
        return job.undoing ? null : outcome;
    }

    // The work is over; an undo asked for meanwhile happens now.
    public void End(Outcome outcome, string error = null)
    {
        lock (sync)
        {
            clock.Stop();
            paused = false;
            Result = outcome;
            Error = error;
            state = undoing ? JobState.Undoing : JobState.Done;
        }
        if (state == JobState.Undoing) Revert();
        else Trim();
    }

    // Only what can still be undone is remembered.
    void Trim()
    {
        lock (all)
        {
            all.RemoveAll(j => j.state != JobState.Running && j.state != JobState.Undoing && !j.CanUndo);
            var old = all.Where(j => j.state == JobState.Done).ToList();
            foreach (var job in old.Take(old.Count - Kept)) all.Remove(job);
        }
    }

    // Finished operations that can be undone, the newest first.
    public static Job[] Undoable()
    {
        lock (all) return all.Where(j => j.state == JobState.Done && j.CanUndo).Reverse().ToArray();
    }

    public void Pause()
    {
        lock (sync)
        {
            if (state != JobState.Running || Stopping) return;
            paused = true;
            clock.Stop();
        }
    }

    public void Resume()
    {
        lock (sync)
        {
            if (state != JobState.Running) return;
            paused = false;
            clock.Start();
        }
    }

    // The files being worked on are completed, no new one is started, and what is made stays.
    public void Finish()
    {
        lock (sync)
        {
            if (state != JobState.Running || undoing) return;
            finishing = true;
            Resume();
        }
    }

    // While running: stop and take back. Afterwards: take back.
    public void Undo()
    {
        lock (sync)
        {
            if (state == JobState.Running)
            {
                undoing = true;
                paused = false;
                return;
            }
            if (state != JobState.Done || steps.Count == 0) return;
            state = JobState.Undoing;
            Problem = null;
        }
        Show(this);
        Images.Background(Revert);
    }

    // Before the app ends: a paused job would keep the process alive for ever.
    // shortcut: a process that is killed leaves a paused FFmpeg suspended; a Windows job object would end it too.
    public static void ReleaseAll()
    {
        Job[] running;
        lock (all) running = all.Where(j => j.paused).ToArray();
        foreach (var job in running) job.Finish();
    }

    // Waits while paused. False when no new piece of work should start.
    public bool Hold()
    {
        while (paused && !Stopping && !Quit()) Thread.Sleep(50);
        return !Stopping;
    }

    // Called before something is written: waits while paused and gives up when the job is being undone.
    public static void Check()
    {
        var job = Current;
        if (job == null) return;
        job.Hold();
        if (job.undoing) throw new OperationCanceledException();
    }

    [DllImport("ntdll.dll")] static extern int NtSuspendProcess(IntPtr process);
    [DllImport("ntdll.dll")] static extern int NtResumeProcess(IntPtr process);

    // A tool such as FFmpeg is frozen for as long as the job is paused.
    public void Pace(Process process)
    {
        if (!paused || Stopping || Quit()) return;
        try
        {
            NtSuspendProcess(process.Handle);
            try { Hold(); }
            finally { NtResumeProcess(process.Handle); }
        }
        catch (InvalidOperationException) { } // it ended in the same instant
    }

    // One more file is through.
    public void Step()
    {
        part = 0;
        Interlocked.Increment(ref done);
    }

    public void Part(double fraction) { part = fraction; }

    // For work whose progress is not counted in files.
    public void Measure(double fraction) { measured = fraction; }

    public void OnUndo(Action step)
    {
        lock (sync) steps.Add(step);
    }

    // A new file of the current job. Undo deletes it, unless somebody has changed it since.
    public static void Wrote(string file)
    {
        var job = Current;
        if (job == null) return;
        var info = new FileInfo(file);
        long length = info.Length;
        var written = info.LastWriteTimeUtc;
        Interlocked.Add(ref job.bytes, length);
        job.OnUndo(() =>
        {
            var now = new FileInfo(file);
            if (!now.Exists) throw new IOException(Path.GetFileName(file) + ": " + Lang.T("taşınmış veya silinmiş."));
            if (now.Length != length || now.LastWriteTimeUtc != written)
                throw new IOException(Path.GetFileName(file) + ": " + Lang.T("sonradan değiştirilmiş; silinmedi."));
            File.Delete(file);
        });
    }

    // A new folder of the current job; report it before the files in it, so that they go first.
    public static void MadeFolder(string folder)
    {
        var job = Current;
        if (job == null) return;
        job.OnUndo(() =>
        {
            if (!Directory.Exists(folder)) return;
            if (Directory.EnumerateFileSystemEntries(folder).Any())
                throw new IOException(Path.GetFileName(folder) + ": " + Lang.T("klasör boş değil; bırakıldı."));
            Directory.Delete(folder);
        });
    }

    // What fails stays on the list, so it can be tried again.
    void Revert()
    {
        Action[] todo;
        lock (sync) todo = steps.ToArray();
        var problems = new List<string>();
        for (int i = todo.Length - 1; i >= 0; i--)
        {
            try
            {
                todo[i]();
                lock (sync) steps.Remove(todo[i]);
            }
            catch (Exception e)
            {
                Log.Error("geri alma: " + Title, e);
                problems.Add(e.Message);
            }
        }
        lock (sync)
        {
            Problem = problems.Count == 0 ? null : string.Join("\n", problems.Distinct().Take(3));
            state = steps.Count == 0 ? JobState.Undone : JobState.Done;
        }
        Trim();
        Reverted(Problem);
    }
}
