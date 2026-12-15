// Ticket 04 (D-087, scratch): checks every new animal part of a layout before it is built.
// Fairness (must pass): goal from 16 start times, goal without calming, every pickup reachable, hidden pickups shown by a gentle bird,
// warnings of at least 0.3 s, no animal catches a player who jumps 0.3 s late, a following animal never pushes, the old lint.
// Targets (rollout counts): traps added against the baseline, trap-plus-animal combinations, bounce pickup, Hard shortcut, final challenge.
using Animal = LandGrand.Rules.Animal; using AnimalRun = LandGrand.Rules.AnimalRun; using AnimalTouch = LandGrand.Rules.AnimalTouch; using AnimalKind = LandGrand.Rules.AnimalKind; using AnimalMove = LandGrand.Rules.AnimalMove; using AnimalPose = LandGrand.Rules.AnimalPose;
static partial class Program {
    public static int FixedLag = -1; // Frames every jump is pressed late; -1 uses the random sloppy lag
    const float Reaction = 0.3f, ComboGap = 120f; const string BaselinePath = "baseline-traps.txt"; // baseline lines: "<SceneName> <trapCount>"

    // Each trap as a stretch of trail. Crumbling ledges and floats count once per group.
    public static List<(float a, float b, string kind)> Traps(Lvl l) {
        var t = new List<(float, float, string)>();
        t.AddRange(l.Pits.Select(p => (p.X, p.X + p.W, "pit")));
        t.AddRange(l.Spikes.Select(s => (s, s + 32f, "spikes")));
        t.AddRange(l.Rollers.Select(r => (Run(r).a, Run(r).b, "roller")));
        foreach (var g in Groups(l.Crumbles.Select(c => c.X).OrderBy(x => x), 40f)) t.Add((g.a, g.b + 32f, "crumble"));
        t.AddRange(l.Winds.Select(w => (w.X, w.X + w.W, "gust")));
        t.AddRange(l.Ices.Select(i => (i.X, i.X + i.W, "ice")));
        t.AddRange(l.Muds.Select(m => (m.X, m.X + m.W, "mud")));
        foreach (var g in Groups(l.Floats.Select(f => f.X).OrderBy(x => x), 80f)) t.Add((g.a, g.b + Rules.FloatWidth, "float"));
        t.AddRange(l.Rocks.Select(r => (r.X - 8f, r.X + 8f, "rockfall"))); // Must stay empty in the game (D-084)
        return t;
    }
    static IEnumerable<(float a, float b)> Groups(IEnumerable<float> xs, float join) {
        float a = float.NaN, b = 0; foreach (var x in xs) { if (!float.IsNaN(a) && x - b <= join) { b = x; continue; } if (!float.IsNaN(a)) yield return (a, b); a = b = x; }
        if (!float.IsNaN(a)) yield return (a, b);
    }
    static (float a, float b) Path(Animal a) => a.Move == AnimalMove.Swooper ? (Math.Min(a.X0, a.X1) - 10, Math.Max(a.X0, a.X1) + 10) : (a.X0 - 12, a.X1 + 12);
    // Animals with a trap within 120 px of their path: one combination each.
    public static List<(Animal an, string trap)> Combos(Lvl l, float from = 0, float to = float.MaxValue) {
        var traps = Traps(l); var o = new List<(Animal, string)>();
        foreach (var a in l.Animals) { var p = Path(a); if (p.b < from || p.a > to) continue;
            var t = traps.FirstOrDefault(x => x.a < p.b + ComboGap && x.b > p.a - ComboGap && x.b > from && x.a < to); if (t.kind != null) o.Add((a, t.kind)); }
        return o;
    }

    static void SaveBaseline() {
        var lines = LandGrand.Rules.LevelCatalog.All.Select(d => $"{d.SceneName} {Traps(Catalog.From(d)).Count}").ToList();
        File.WriteAllLines(BaselinePath, lines); Console.WriteLine($"wrote {BaselinePath}: {lines.Count} levels");
    }
    public static int BaselinePublic(string scene) => Baseline(scene);
    static int Baseline(string scene) { if (!File.Exists(BaselinePath)) return -1; var line = File.ReadAllLines(BaselinePath).FirstOrDefault(x => x.Split(' ')[0] == scene); return line == null ? -1 : int.Parse(line.Split(' ')[1]); }

    static (bool ok, float t, string why, Stats st) Late(Lvl l, float t0) { FixedLag = (int)Math.Round(Reaction * 60); noise = new Random(0); lagLeft = -1; var r = Bot(l, t0); FixedLag = -1; noise = null; return r; }

    // Runs every check; prints the verdict, the counts and every failure. Returns true when the fairness checks pass.
    public static bool Cover(Lvl l, bool normal, int baseTraps, bool print = true) {
        var fail = new List<string>(); var miss = new List<string>();
        var ok = ReachableLedges(l);
        foreach (var k in l.Pickups.Where(k => !Reach(l, k, ok))) fail.Add($"pickup {k.Kind}@{k.X} unreachable");
        var runs = Enumerable.Range(0, 16).Select(k => Bot(l, k * 0.25f)).ToList(); int good = runs.Count(r => r.ok);
        if (good < 16) fail.Add($"goal from {good}/16 start times ({runs.First(r => !r.ok).why})");
        Sim.NoCalm = true; var calmless = Enumerable.Range(0, 4).Select(k => Bot(l, k)).ToList(); Sim.NoCalm = false;
        if (calmless.Any(r => !r.ok)) fail.Add($"goal without calming fails: {calmless.First(r => !r.ok).why}");
        var none = l with { Animals = new Animal[0] };
        var caught = Enumerable.Range(0, 16).Select(k => (k, r: Late(l, k * 0.25f))).Where(x => !x.r.ok && Late(none, x.k * 0.25f).ok).ToList();
        if (caught.Count > 0) fail.Add($"an animal catches a 0.3 s late player in {caught.Count}/16 ({caught[0].r.why})");
        if (AnimalRun.WarnSeconds < Reaction || AnimalRun.DiveAt - AnimalRun.ShadowAt < Reaction) fail.Add("a warning is shorter than 0.3 s");
        foreach (var k in l.Pickups.Where(k => k.Hidden)) if (!l.Animals.Any(a => a.Perch.HasValue && a.Perch.Value.X == k.X && a.Perch.Value.Y == k.Y && a.Move == AnimalMove.Swooper && !a.Dangerous)) fail.Add($"hidden {k.Kind}@{k.X} has no gentle bird");
        foreach (var a in l.Animals.Where(a => a.Perch.HasValue)) if (!l.Pickups.Any(k => k.Hidden && k.X == a.Perch.Value.X && k.Y == a.Perch.Value.Y)) fail.Add($"{a.Kind} {a.X0} perches where no pickup is hidden");
        foreach (var a in l.Animals.Where(a => a.Move == AnimalMove.Walker && !a.Dangerous)) if (FollowPushes(a)) fail.Add($"{a.Kind} {a.X0} pushes while following");
        var lint = normal ? NormalLint(l) : HardLint(l); lint.RemoveAll(x => x.Contains("secret")); lint.AddRange(AnimalLint(l)); fail.AddRange(lint.Select(x => "lint: " + x));
        if (l.Rocks.Length > 0) fail.Add("falling rocks present (D-084)");

        // Targets
        var okNone = ReachableLedges(none);
        var bouncePickups = l.Pickups.Where(k => !Reach(none, k, okNone)).ToList();
        var shortcuts = ok.Where(i => !okNone.Contains(i)).Select(i => l.Ledges[i]).Where(e => !l.Pickups.Any(k => k.X >= e.X && k.X <= e.X + e.W && k.Y == e.Top)).ToList();
        int traps = Traps(l).Count, added = baseTraps < 0 ? -1 : traps - baseTraps; var combos = Combos(l);
        float lastFlag = l.Checkpoints.Length > 0 ? l.Checkpoints.Max() : 0; var final = Combos(l, lastFlag + 100, l.Goal - 100);
        int kinds = l.Animals.Select(a => a.Kind).Distinct().Count();
        if (bouncePickups.Count < 1) miss.Add("no bounce pickup");
        if (normal) { if (added >= 0 && (added < 2 || added > 3)) miss.Add($"traps added {added} (want 2-3)"); if (combos.Count < 1) miss.Add("no combination"); if (kinds < 1) miss.Add("no animal"); }
        else { if (added >= 0 && (added < 4 || added > 6)) miss.Add($"traps added {added} (want 4-6)"); if (combos.Count < 3) miss.Add($"{combos.Count} combinations (want 3)"); if (final.Count < 1) miss.Add("no final challenge"); if (shortcuts.Count < 1) miss.Add("no bounce shortcut"); if (kinds < 2) miss.Add($"{kinds} animal type (want 2)"); }
        if (l.Pickups.Count(k => k.Hidden) > 1) miss.Add("more than one hidden pickup");
        if (print) {
            Console.WriteLine($"   cover {l.Name}: fairness {(fail.Count == 0 ? "PASS" : "FAIL")}, targets {(miss.Count == 0 ? "met" : "not met")}");
            Console.WriteLine($"      traps {traps} (added {(added < 0 ? "?" : added.ToString())}); combinations {combos.Count} [{string.Join(", ", combos.Select(c => $"{c.an.Kind}@{c.an.X0}+{c.trap}"))}]; final challenge {(final.Count > 0 ? "yes" : "no")}; animal types {kinds}");
            Console.WriteLine($"      bounce pickups [{string.Join(" ", bouncePickups.Select(k => $"{k.Kind}@{k.X}"))}]; bounce shortcut ledges [{string.Join(" ", shortcuts.Select(e => e.X))}]; hidden [{string.Join(" ", l.Pickups.Where(k => k.Hidden).Select(k => $"{k.Kind}@{k.X}"))}]; flees in 16 runs {runs.Sum(r => r.st.Flees)}; late player caught by an animal {caught.Count}/16");
            foreach (var f in fail) Console.WriteLine($"      FAIL {f}");
            foreach (var m in miss) Console.WriteLine($"      target {m}");
        }
        return fail.Count == 0;
    }

    // A gentle walker beside a player who stands still for 8 s: it may come close, but never pushes or traps.
    static bool FollowPushes(Animal a) {
        foreach (float side in new[] { -1f, 1f }) {
            float x = side < 0 ? a.X0 - 90 : a.X1 + 90; var run = new AnimalRun(a);
            for (int f = 0; f < 480; f++) { run.Update(1f / 60f, x); if (run.Touch(x, 0, Sim.W, Sim.H, false) != AnimalTouch.None) return true; }
        }
        return false;
    }

    public static Lvl Trial(string scene) => Catalog.From(LandGrand.Rules.LevelCatalog.All.First(d => d.SceneName == scene));
    static void CoverTrials() {
        // The trial layouts as they are in the game now (no falling rocks, D-084); traps added are counted against the old layouts without their rocks.
        int nBase = Traps(TrialLevels.N1Before with { Rocks = new Rock[0] }).Count, hBase = Traps(TrialLevels.H1Before with { Rocks = new Rock[0] }).Count;
        Cover(Trial("MountainsNormal1"), true, nBase);
        Cover(Trial("MountainsHard1"), false, hBase);
        int caught = 0;
        foreach (var (name, l) in Broken.All) { bool pass = Cover(l, false, hBase); Console.WriteLine($"   broken \"{name}\": {(pass ? "NOT CAUGHT" : "caught")}"); if (!pass) caught++; }
        Console.WriteLine($"broken layouts caught: {caught}/{Broken.All.Length}");
    }
}

// Deliberately broken versions of the Hard trial; the checker must fail every one.
static class Broken {
    static readonly Lvl H1 = Program.Trial("MountainsHard1");
    static Animal Pig(float a, float b) => new(AnimalKind.WildPig, AnimalMove.Charger, a, b, true);
    static Animal Kite(float a, float b, float p, LandGrand.Rules.Spot? perch = null) => new(AnimalKind.Kite, AnimalMove.Swooper, a, b, false, p, perch: perch);
    public static readonly (string, Lvl)[] All = {
        ("hidden pickup without a bird", H1 with { Name = "broken hidden", Animals = H1.Animals.Select(a => a.Perch.HasValue ? Kite(a.X0, a.X1, a.Phase) : a).ToArray() }),
        ("charger right after a pit", H1 with { Name = "broken pig at pit", Animals = H1.Animals.Append(Pig(3070, 3200)).ToArray() }),
        ("bird perches where nothing is hidden", H1 with { Name = "broken perch", Animals = H1.Animals.Select(a => a.Kind == AnimalKind.Kite && a.X0 == 8180 ? Kite(a.X0, a.X1, a.Phase, new LandGrand.Rules.Spot(9000, 0)) : a).ToArray() }),
        ("charger guarding the only way past spikes", H1 with { Name = "broken pig wall", Animals = H1.Animals.Append(Pig(5280, 5390)).Append(Pig(5460, 5580)).ToArray() }),
        ("kite diving onto a pit landing", H1 with { Name = "broken kite over pit", Animals = H1.Animals.Append(Kite(3040, 3100, 0)).Append(Kite(3060, 3120, 2)).ToArray() }),
        ("animal near the goal", H1 with { Name = "broken goal", Animals = H1.Animals.Append(Pig(9330, 9400)).ToArray() }),
    };
}
