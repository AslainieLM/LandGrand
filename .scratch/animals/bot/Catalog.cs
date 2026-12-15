// Reads the real game LevelCatalog and turns each level into the bot's Lvl record (D-087, scratch).
// Only the animal types are shared; every other game type is reached through G so the bot's records keep their names.
using G = LandGrand.Rules;
static class Catalog {
    public static Lvl From(G.LevelData d, bool oldBats = true) {
        var y = d.Layout;
        var pits = d.Hazards.Where(h => h.Type == G.HazardType.Pit).Select(h => new Pit(h.Place.X, h.Width)).ToArray();
        var spikes = d.Hazards.Where(h => h.Type == G.HazardType.Spikes).SelectMany(h => Enumerable.Range(0, Math.Max(1, (int)Math.Round(h.Width / 32f))).Select(i => h.Place.X + 32f * i)).ToArray();
        var rollers = y.RollingBoulders.Select(b => new Roller(b.Spawn, b.End, b.Offset, -1)).Concat(y.Logs.Select(g => new Roller(g.Spawn, g.End, g.Offset, g.Direction))).ToArray();
        return new Lvl(d.SceneName, y.Width, d.Goal.X, d.Checkpoints.Select(c => c.X).ToArray(), pits, spikes,
            y.Boulders.Select(b => new Boulder(b.X, b.Size == G.BoulderSize.Big)).ToArray(),
            y.Ledges.Select(e => new Ledge(e.X, e.Top, e.Width)).ToArray(),
            y.CrumbleLedges.Select(c => new Crumble(c.X, c.Top)).ToArray(),
            y.Rockfalls.Select(r => new Rock(r.X, r.Offset)).ToArray(),
            y.MovingPlatforms.Where(p => !p.IsVertical).Select(p => new Platform(p.X0, p.X1, p.Top)).ToArray(),
            y.WindZones.Select(w => new Wind(w.X, w.Width, w.Offset)).ToArray(),
            y.Vents.Select(v => new Vent(v.X)).ToArray(), rollers,
            y.IceZones.Select(i => new Ice(i.X, i.Width)).ToArray(),
            d.Pickups.Select(k => new Pickup(k.Kind.Id, k.Place.X, k.Place.Y) { Hidden = k.Hidden }).ToArray(),
            y.SandZones.Select(s => new Sand(s.X, s.Width)).ToArray())
        {
            Animals = y.Animals.ToArray(),
            Updrafts = y.Updrafts.Select(u => new Updraft(u.X, u.Top)).ToArray(),
            Straws = y.StrawPiles.Select(s => new Straw(s.X)).ToArray(),
            Muds = y.MudZones.Select(m => new Mud(m.X, m.Width)).ToArray(),
            Pools = y.Pools.Select(p => new Pool(p.X, p.Width)).ToArray(),
            Floats = y.Floats.Select(f => new Float(f.X)).ToArray(),
            Currents = y.Currents.Select(c => new Current(c.X, c.Width, c.Direction)).ToArray(),
            Balloons = y.MovingPlatforms.Where(p => p.IsVertical).Select(p => new Balloon(p.X0, p.Top, p.HighTop, p.Phase)).ToArray(),
            Bats = BatsOf(y),
        };
    }
    // The old bat loops while the game still has them; empty once ticket 02 removes the Bat rule.
    static Bat[] BatsOf(G.LevelLayout y) {
        var p = typeof(G.LevelLayout).GetProperty("Bats"); if (p == null) return new Bat[0];
        var list = (System.Collections.IEnumerable)p.GetValue(y); var o = new List<Bat>();
        foreach (var b in list) { dynamic d = b; o.Add(new Bat(d.Center.X, d.Center.Y, d.RadiusX, d.RadiusY, d.Period, d.Phase)); }
        return o.ToArray();
    }
    public static IEnumerable<G.LevelData> Named(IEnumerable<string> scenes) => G.LevelCatalog.All.Where(l => scenes.Contains(l.SceneName));
}
