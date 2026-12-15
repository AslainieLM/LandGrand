// Ticket 06 (D-087, scratch): proposals for Mountains Normal 2-5, built on the game levels as they are now.
using Animal = LandGrand.Rules.Animal; using AnimalKind = LandGrand.Rules.AnimalKind;
static class MountainsNormalLevels {
    static Lvl Game(string scene) => Program.Trial(scene);
    static Animal A(AnimalKind k, float a, float b) => Animal.Of(k, a, b);
    static Pickup[] Move(Pickup[] p, float fromX, float x, float y) => p.Select(k => k.X == fromX ? k with { X = x, Y = y } : k).ToArray();
    static float[] Add(float[] s, params float[] more) => s.Concat(more).OrderBy(x => x).ToArray();

    public static Lvl N2 { get { var g = Game("MountainsNormal2"); return g with { Name = "N2 Pinatubo proposal",
        Spikes = Add(g.Spikes, 1800, 3700, 5480),
        Ledges = g.Ledges.Append(new Ledge(3360, 88, 64)).ToArray(),
        Pickups = Move(g.Pickups, 3000, 3392, 88),
        Animals = new[] { A(AnimalKind.WildPig, 1000, 1160), A(AnimalKind.WildPig, 3240, 3380), A(AnimalKind.WildPig, 5600, 5740) } }; } }

    public static Lvl N3 { get { var g = Game("MountainsNormal3"); return g with { Name = "N3 Matutum proposal",
        Spikes = Add(g.Spikes, 4050, 6400),
        Ledges = g.Ledges.Append(new Ledge(630, 88, 64)).ToArray(),
        Pickups = Move(g.Pickups, 1292, 662, 88),
        Animals = new[] { A(AnimalKind.Macaque, 600, 720), A(AnimalKind.Macaque, 2750, 2880), A(AnimalKind.Macaque, 5850, 5980) } }; } }

    public static Lvl N4 { get { var g = Game("MountainsNormal4"); return g with { Name = "N4 Apo proposal",
        Spikes = Add(g.Spikes, 2750, 4470, 6000),
        Ledges = g.Ledges.Append(new Ledge(2120, 88, 64)).ToArray(),
        Pickups = Move(g.Pickups, 2200, 2152, 88),
        Animals = new[] { A(AnimalKind.WildPig, 2000, 2150), A(AnimalKind.WildPig, 4200, 4350), A(AnimalKind.WildPig, 5700, 5850) } }; } }

    public static Lvl N5 { get { var g = Game("MountainsNormal5"); return g with { Name = "N5 Everest proposal",
        Spikes = Add(g.Spikes, 1900, 3150, 4480),
        Ledges = g.Ledges.Append(new Ledge(330, 88, 64)).ToArray(),
        Pickups = Move(g.Pickups, 1232, 362, 88),
        Animals = new[] { A(AnimalKind.Yak, 300, 420), A(AnimalKind.Yak, 4300, 4420), A(AnimalKind.Yak, 5850, 5960) } }; } }

    // Tries ledge places over a charger to find one that only a bounce reaches.
    public static void Probe(Lvl l, float pickupX) {
        foreach (float x in new float[] { -80, -40, 0, 40, 80, 120, 160 }) foreach (float y in new float[] { 80, 84, 88 }) {
            var a = l.Animals.OrderBy(q => Math.Abs(q.X0 - pickupX)).First(); float lx = a.X0 + x;
            var t = l with { Ledges = l.Ledges.Take(l.Ledges.Length - 1).Append(new Ledge(lx, y, 64)).ToArray(), Pickups = l.Pickups.Select(k => k.X == pickupX ? k with { X = lx + 32, Y = y } : k).ToArray() };
            var none = t with { Animals = new Animal[0] }; var k2 = t.Pickups.First(k => k.X == lx + 32);
            Console.WriteLine($"   {l.Name} ledge {lx},{y}: with animal {Program.ReachPublic(t, k2)}, without {Program.ReachPublic(none, k2)}");
        }
    }
    public static void Check() {
        if (Environment.GetCommandLineArgs().Contains("probe")) { Probe(N2, 3282); Probe(N4, 2092); return; }
        foreach (var (l, scene) in new[] { (N2, "MountainsNormal2"), (N3, "MountainsNormal3"), (N4, "MountainsNormal4"), (N5, "MountainsNormal5") }) { Program.ReportPublic(l, true); Program.Cover(l, true, Program.BaselinePublic(scene)); }
    }
}
