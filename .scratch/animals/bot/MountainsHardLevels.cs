// Ticket 07 (D-087, scratch): proposals for Mountains Hard 2-7, built on the game levels as they are now.
using Animal = LandGrand.Rules.Animal; using AnimalKind = LandGrand.Rules.AnimalKind; using Spot = LandGrand.Rules.Spot;
static class MountainsHardLevels {
    static Animal A(AnimalKind k, float a, float b) => Animal.Of(k, a, b);
    static Animal Bird(AnimalKind k, float a, float b, float phase, Spot? perch = null) => Animal.Of(k, a, b, phase, perch);
    static float[] Add(float[] s, params float[] more) => s.Concat(more).OrderBy(x => x).ToArray();
    static Pickup[] Hide(Pickup[] p, float x) => p.Select(k => k.X == x ? k with { Hidden = true } : k).ToArray();

    // Finds a ledge near an animal that only a bounce on it reaches (with animals yes, without no).
    // Probe after the movement change (D-088): moves the bounce ledge at oldX and its pickup to the first spot that only a bounce reaches.
    public static void Refit(string scene, float oldX, float width = 0) {
        var g = Program.Trial(scene); int li = Array.FindIndex(g.Ledges, e => e.X == oldX); var e0 = g.Ledges[li]; if (width > 0) e0 = e0 with { W = width };
        var k = g.Pickups.FirstOrDefault(p => p.X > e0.X && p.X < e0.X + e0.W && p.Y == e0.Top); bool animals = g.Animals.Length > 0;
        var rest = g with { Ledges = g.Ledges.Where((e, i) => i != li).ToArray(), Pickups = g.Pickups.Where(p => p != k).ToArray() };
        foreach (float y in new float[] { e0.Top, e0.Top + 8, e0.Top - 8, e0.Top - 16, e0.Top - 24 }) foreach (float dx in new float[] { 0, 20, 40, 60, 80, 100, 120, -20, -40, -60, -80, -100, -120 }) {
            float lx = oldX + dx; var t = rest with { Ledges = rest.Ledges.Append(new Ledge(lx, y, e0.W)).ToArray() };
            if (k != null) t = t with { Pickups = t.Pickups.Append(k with { X = lx + (k.X - e0.X), Y = y }).ToArray() };
            var none = t with { Animals = new Animal[0] }; int i = t.Ledges.Length - 1;
            bool with = k != null ? Program.ReachPublic(t, t.Pickups.Last()) : Program.ReachLedges(t).Contains(i);
            bool without = animals && (k != null ? Program.ReachPublic(none, none.Pickups.Last()) : Program.ReachLedges(none).Contains(i));
            if (with && !without) { Console.WriteLine($"{scene}: ledge {oldX} -> {lx},{y} width {e0.W} works"); return; }
        }
        Console.WriteLine($"{scene}: no spot near {oldX} at width {e0.W}");
    }
    static (float x, float y)? Fit(Lvl l, Animal a, float w, bool pickup) {
        foreach (float y in new float[] { 88, 96 }) foreach (float dx in new float[] { 30, 0, 60, 120, 160 }) {
            float lx = a.X0 + dx; var t = l with { Ledges = l.Ledges.Append(new Ledge(lx, y, w)).ToArray() };
            int i = t.Ledges.Length - 1; var none = t with { Animals = new Animal[0] };
            if (Program.ReachLedges(t).Contains(i) && !Program.ReachLedges(none).Contains(i)) return (lx, y);
        }
        return null;
    }
    // Adds the bounce pickup ledge (moving pickup fromX onto it) and a wide shortcut ledge.
    static Lvl Bounce(Lvl l, int pickAnimal, float fromX, int cutAnimal, float cutW) {
        var a = l.Animals[pickAnimal]; var f = Fit(l, a, 64, true);
        if (f == null) { Console.WriteLine($"   {l.Name}: no pickup ledge near {a.Kind} {a.X0}"); return l; }
        var (px, py) = f.Value;
        l = l with { Ledges = l.Ledges.Append(new Ledge(px, py, 64)).ToArray(), Pickups = l.Pickups.Select(k => k.X == fromX ? k with { X = px + 32, Y = py } : k).ToArray() };
        var c = l.Animals[cutAnimal]; (float x, float y)? g = null;
        foreach (var i in new[] { cutAnimal, 2 }) foreach (var w in new[] { cutW, 128f }) { if (g != null) break; c = l.Animals[i]; g = Fit(l, c, w, false); if (g != null) cutW = w; }
        if (g == null) { Console.WriteLine($"   {l.Name}: no shortcut ledge near {c.Kind} {c.X0}"); return l; }
        Console.WriteLine($"   {l.Name}: pickup ledge {px},{py} (from {fromX}); shortcut ledge {g.Value.x},{g.Value.y} width {cutW}");
        return l with { Ledges = l.Ledges.Append(new Ledge(g.Value.x, g.Value.y, cutW)).ToArray() };
    }

    public static Lvl H2 { get { var g = Program.Trial("MountainsHard2"); var l = g with { Name = "H2 Sierra Madre proposal",
        Spikes = Add(g.Spikes, 1500, 5200, 6650, 7900, 8820), Pickups = Hide(g.Pickups, 7804),
        Animals = new[] { A(AnimalKind.Monitor, 500, 650), A(AnimalKind.Monitor, 5700, 5850), A(AnimalKind.Monitor, 8600, 8750),
            Bird(AnimalKind.LuzonHornbill, 7400, 7540, 0f, new Spot(7804f, 72f)), Bird(AnimalKind.LuzonHornbill, 3300, 3440, 1f) } };
        return Bounce(l, 0, 1732, 1, 160); } }
    public static Lvl H3 { get { var g = Program.Trial("MountainsHard3"); var l = g with { Name = "H3 Kitanglad proposal",
        Spikes = Add(g.Spikes, 830, 3100, 5500, 7900, 9050),
        Animals = new[] { A(AnimalKind.Deer, 600, 720), A(AnimalKind.Deer, 3400, 3520), A(AnimalKind.Deer, 7700, 7820),
            Bird(AnimalKind.PhilippineEagle, 4500, 4640, 0f), Bird(AnimalKind.PhilippineEagle, 8600, 8740, 1f) } };
        return Bounce(l, 0, 1292, 1, 160); } }
    public static Lvl H4 { get { var g = Program.Trial("MountainsHard4"); var l = g with { Name = "H4 Hamiguitan proposal",
        Spikes = Add(g.Spikes.Select(s => s == 9300 ? 9250f : s).ToArray(), 600, 1700, 3400, 6400, 7600), Pickups = Hide(g.Pickups, 4932),
        Animals = new[] { A(AnimalKind.Macaque, 2550, 2680), A(AnimalKind.Macaque, 5100, 5230), A(AnimalKind.Macaque, 8900, 9020),
            Bird(AnimalKind.MindanaoHornbill, 4400, 4540, 0f, new Spot(4932f, 48f)), Bird(AnimalKind.MindanaoHornbill, 2950, 3080, 1f) } };
        return Bounce(l, 0, 1432, 1, 160); } }
    public static Lvl H5 { get { var g = Program.Trial("MountainsHard5"); var l = g with { Name = "H5 Matterhorn proposal",
        Spikes = Add(g.Spikes, 3950, 4250, 7600, 7900), Pickups = Hide(g.Pickups, 5504),
        Winds = g.Winds.Select(w => w.X == 9080 ? w with { W = 240 } : w).ToArray(),
        Rollers = g.Rollers.Select(r => r.Spawn == 4700 ? r with { Spawn = 4680, End = 4460 } : r).ToArray(),
        Animals = new[] { A(AnimalKind.Ibex, 600, 720), A(AnimalKind.Ibex, 5200, 5330), A(AnimalKind.Ibex, 8000, 8120),
            Bird(AnimalKind.Chough, 5850, 5990, 0f, new Spot(5504f, 72f)), Bird(AnimalKind.Chough, 3300, 3440, 1f) } };
        return Bounce(l, 0, 2032, 2, 160); } }
    public static Lvl H6 { get { var g = Program.Trial("MountainsHard6"); var l = g with { Name = "H6 Kilimanjaro proposal",
        Spikes = Add(g.Spikes, 1750, 5000, 5150, 7800), Pickups = Hide(g.Pickups, 8632),
        Animals = new[] { A(AnimalKind.BlueMonkey, 560, 680), A(AnimalKind.BlueMonkey, 5900, 6030), A(AnimalKind.BlueMonkey, 8000, 8120),
            Bird(AnimalKind.Raven, 8300, 8440, 0f, new Spot(8632f, 48f)), Bird(AnimalKind.Raven, 2750, 2880, 1f) } };
        return Bounce(l, 0, 2100, 1, 160); } }
    public static Lvl H7 { get { var g = Program.Trial("MountainsHard7"); var l = g with { Name = "H7 Mauna Kea proposal",
        Spikes = Add(g.Spikes, 1700, 2550, 3350, 6100, 8150), Pickups = Hide(g.Pickups, 6732),
        Animals = new[] { A(AnimalKind.Nene, 480, 600), A(AnimalKind.Nene, 5150, 5280), A(AnimalKind.Nene, 7400, 7520),
            Bird(AnimalKind.Hawk, 6800, 6940, 0f, new Spot(6732f, 48f)), Bird(AnimalKind.Hawk, 4400, 4540, 1f) } };
        return Bounce(l, 0, 1932, 1, 160); } }

    public static void Check(string[] args) {
        var all = new (string s, System.Func<Lvl> f)[] { ("MountainsHard2", () => H2), ("MountainsHard3", () => H3), ("MountainsHard4", () => H4), ("MountainsHard5", () => H5), ("MountainsHard6", () => H6), ("MountainsHard7", () => H7) };
        foreach (var (s, f) in all) { if (args.Any(x => x.StartsWith("MountainsHard")) && !args.Contains(s)) continue; var l = f(); Program.ReportPublic(l, false); Program.Cover(l, false, Program.BaselinePublic(s)); }
    }
}
