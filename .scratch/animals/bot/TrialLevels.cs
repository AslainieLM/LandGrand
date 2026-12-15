// The two trial layouts (D-082). "Before" is the level as it is in the game; "After" is the proposal.
using Animal = LandGrand.Rules.Animal; using AnimalRun = LandGrand.Rules.AnimalRun; using AnimalTouch = LandGrand.Rules.AnimalTouch; using AnimalKind = LandGrand.Rules.AnimalKind; using AnimalMove = LandGrand.Rules.AnimalMove; using AnimalPose = LandGrand.Rules.AnimalPose; // only the animal types, so the bot's own records keep their names
static class TrialLevels {
    static Boulder S(float x) => new(x, false);
    static Boulder B(float x) => new(x, true);
    static Crumble[] Bridge(float x) => new[] { new Crumble(x, 0), new Crumble(x + 32, 0), new Crumble(x + 64, 0) };
    static Animal Deer(float a, float b) => new(AnimalKind.Deer, AnimalMove.Walker, a, b);
    static Animal Pig(float a, float b) => new(AnimalKind.WildPig, AnimalMove.Charger, a, b, true);
    static Animal Kite(float a, float b, float phase) => new(AnimalKind.Kite, AnimalMove.Swooper, a, b, false, phase);

    public static readonly Lvl N1Before = new("N1 Pulag before", 7200, 7040, new float[] { 2400, 4800 },
        new[] { new Pit(900, 48), new Pit(2000, 96), new Pit(3300, 56), new Pit(5200, 64), new Pit(6200, 96) },
        new float[] { 1700, 4150, 5550, 6850 },
        new[] { S(420), B(1480), S(2650), B(3950), S(4450), B(5850), S(6650) },
        new[] { new Ledge(700, 40, 64), new Ledge(3580, 40, 64), new Ledge(3660, 72, 48) },
        new[] { new Crumble(1150, 40), new Crumble(1220, 64) }.Concat(Bridge(2000)).Concat(Bridge(6200)).ToArray(),
        new Rock[0], new Platform[0], new Wind[0], new Vent[0], new Roller[0], new Ice[0],
        new[] { new Pickup("sandstone", 732, 40), new Pickup("clay", 1236, 64), new Pickup("granite", 2560, 0), new Pickup("feldspar", 3000, 24), new Pickup("sandstone", 3684, 72), new Pickup("clay", 5232, 40), new Pickup("granite", 6500, 48) });
    public static readonly Lvl N1 = N1Before with { Name = "N1 Pulag after",
        Spikes = new float[] { 1330, 1700, 2900, 3430, 4150, 5330, 5550, 6850 },
        Rocks = new[] { new Rock(1790, 0.5f), new Rock(3120, 0), new Rock(4250, 2f), new Rock(4620, 1f) },
        Ledges = N1Before.Ledges.Append(new Ledge(6440, 80, 64)).ToArray(),
        Pickups = N1Before.Pickups.Take(6).Append(new Pickup("granite", 6472, 80)).ToArray(),
        Animals = new[] { Deer(540, 650), Deer(5400, 5510), Deer(6370, 6580) } };

    public static readonly Lvl H1Before = new("H1 Mayon before", 9600, 9440, new float[] { 2400, 4800, 7200 },
        new[] { new Pit(1500, 56), new Pit(3000, 64), new Pit(4200, 64), new Pit(6600, 64), new Pit(8200, 64) },
        new float[] { 1200, 2800, 4000, 5400, 7000, 8400 },
        new[] { S(400), B(1650), S(2150), B(3250), S(5800), B(6800), S(7350), B(7950), S(9200) },
        new[] { new Ledge(1000, 40, 64), new Ledge(3700, 48, 64), new Ledge(6300, 40, 64), new Ledge(6380, 72, 48), new Ledge(8700, 48, 64) },
        new Crumble[0], new[] { new Rock(2600, 0), new Rock(4500, 1.0f), new Rock(8600, 0.5f) }, new Platform[0], new Wind[0], new Vent[0],
        new[] { new Roller(900, 700, 0), new Roller(2000, 1800, 1.0f), new Roller(3600, 3380, 0), new Roller(5200, 4980, 2.0f), new Roller(6200, 5980, 0.5f), new Roller(7800, 7580, 1.5f), new Roller(9000, 8780, 0) },
        new Ice[0],
        new[] { new Pickup("scoria", 1032, 40), new Pickup("hornblende", 1528, 48), new Pickup("scoria", 2600, 0), new Pickup("andesite", 3732, 48), new Pickup("hornblende", 4232, 40),
                new Pickup("scoria", 6332, 40), new Pickup("hornblende", 6404, 72), new Pickup("scoria", 8732, 48), new Pickup("hornblende", 9216, 24) });
    public static readonly Lvl H1 = H1Before with { Name = "H1 Mayon after",
        Pits = new[] { new Pit(1500, 56), new Pit(3000, 64), new Pit(4200, 64), new Pit(6600, 64), new Pit(8200, 96) },
        Spikes = new float[] { 1200, 2800, 3140, 4000, 5400, 7000, 8400 },
        Rocks = new[] { new Rock(1380, 1.5f), new Rock(2600, 0), new Rock(4500, 1.0f), new Rock(6940, 0.5f), new Rock(8500, 2f), new Rock(8600, 0.5f) },
        Crumbles = Bridge(8200), Vents = new[] { new Vent(3840) },
        Ledges = H1Before.Ledges.Concat(new[] { new Ledge(3900, 100, 96), new Ledge(4040, 100, 96), new Ledge(4180, 100, 96) }).ToArray(),
        Animals = new[] { Pig(470, 650), Pig(4295, 4455), Kite(5560, 5700, 0), Kite(8180, 8320, 1f), Pig(9050, 9180) } };
}
