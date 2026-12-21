using System;
using System.Collections.Generic;
using IceSlide.Domain;

namespace IceSlide.Application
{
    /// <summary>Loads stage-schema/1 JSON into a StageDef. Schema errors are collected in StageDef.SchemaErrors.</summary>
    public static class StageJsonLoader
    {
        public static StageDef Load(string json)
        {
            StageDef def = new StageDef();
            object parsed = SimpleJson.Parse(json);
            Dictionary<string, object> root = SimpleJson.Obj(parsed);
            if (root == null) { def.SchemaErrors.Add("root must be a JSON object"); return def; }

            def.Id = SimpleJson.Str(root, "id", null);
            def.Chapter = SimpleJson.Str(root, "chapter", null);
            def.Title = SimpleJson.Str(root, "title", null);
            def.Tier = SimpleJson.Str(root, "tier", null);
            def.Type = SimpleJson.Str(root, "type", null);
            def.TeachingPurpose = SimpleJson.Str(root, "teaching_purpose", null);
            string sv = SimpleJson.Str(root, "schema_version", null);
            if (sv != "stage-schema/1") def.SchemaErrors.Add("schema_version must be stage-schema/1");

            Dictionary<string, object> grid = SimpleJson.Child(root, "grid");
            if (grid == null) { def.SchemaErrors.Add("grid is missing"); return def; }
            def.Cols = SimpleJson.Int(grid, "cols", 0);
            def.Rows = SimpleJson.Int(grid, "rows", 0);
            def.Tile = SimpleJson.Int(grid, "tile", 0);
            List<object> cells = SimpleJson.ChildArr(grid, "cells");
            if (cells == null) { def.SchemaErrors.Add("grid.cells is missing"); return def; }
            if (cells.Count != def.Rows) def.SchemaErrors.Add("grid.cells row count " + cells.Count + " != rows " + def.Rows);
            def.Terrain = new TerrainKind[Math.Max(1, def.Cols) * Math.Max(1, def.Rows)];
            for (int r = 0; r < cells.Count && r < def.Rows; r++)
            {
                string row = cells[r] as string;
                if (row == null) { def.SchemaErrors.Add("grid row " + r + " is not a string"); continue; }
                if (row.Length != def.Cols) def.SchemaErrors.Add("grid row " + r + " length " + row.Length + " != cols " + def.Cols);
                for (int c = 0; c < row.Length && c < def.Cols; c++)
                {
                    TerrainKind k;
                    if (!StageKinds.ParseTerrain(row[c], out k)) def.SchemaErrors.Add("unknown terrain char '" + row[c] + "' at (" + c + "," + r + ")");
                    def.Terrain[c + r * Math.Max(1, def.Cols)] = k;
                }
            }

            List<object> objs = SimpleJson.ChildArr(root, "objects");
            if (objs != null)
            {
                for (int i = 0; i < objs.Count; i++)
                {
                    Dictionary<string, object> od = SimpleJson.Obj(objs[i]);
                    if (od == null) { def.SchemaErrors.Add("objects[" + i + "] is not an object"); continue; }
                    StageObject o = new StageObject();
                    o.Uid = SimpleJson.Str(od, "uid", null);
                    o.Kind = SimpleJson.Str(od, "kind", null);
                    o.ObjId = SimpleJson.Str(od, "obj", null);
                    int[] cell = IntPair(od, "cell", -1, -1);
                    o.X = cell[0]; o.Y = cell[1];
                    o.TimelineId = SimpleJson.Str(od, "timeline_id", null);
                    o.Trigger = SimpleJson.Str(od, "trigger", null);
                    o.HoldAtEnd = SimpleJson.Bool(od, "hold_at_end", false);
                    o.PlayerToggle = SimpleJson.Bool(od, "player_toggle", false);
                    o.LinkedSwitch = SimpleJson.Str(od, "linked_switch", null);
                    o.HoldTicks = SimpleJson.Int(od, "hold_ticks", 48);
                    int[] sb = IntPair(od, "state_b", o.X, o.Y);
                    o.StateBX = sb[0]; o.StateBY = sb[1];
                    o.AngleADeg = SimpleJson.Int(od, "angle_a_deg", 0);
                    o.AngleBDeg = SimpleJson.Int(od, "angle_b_deg", -30);
                    o.BeamLen = SimpleJson.Int(od, "beam_len", 192);
                    o.BeamThick = SimpleJson.Int(od, "beam_thick", 20);
                    List<object> cs = SimpleJson.ChildArr(od, "cells");
                    if (cs != null)
                        for (int k = 0; k < cs.Count; k++)
                        {
                            int[] cc = ToPair(cs[k]);
                            if (cc != null) o.Cells.Add(new Cell(cc[0], cc[1]));
                        }
                    List<object> pads = SimpleJson.ChildArr(od, "pad_cells");
                    if (pads != null)
                        for (int k = 0; k < pads.Count; k++)
                        {
                            int[] pc = ToPair(pads[k]);
                            if (pc != null) o.PadCells.Add(new Cell(pc[0], pc[1]));
                        }
                    List<object> sockets = SimpleJson.ChildArr(od, "sockets");
                    if (sockets != null)
                        for (int k = 0; k < sockets.Count; k++) { string s = sockets[k] as string; if (s != null) o.Sockets.Add(s); }
                    def.Objects.Add(o);
                }
            }

            Dictionary<string, object> goal = SimpleJson.Child(root, "goal");
            if (goal != null)
            {
                def.ExitUid = SimpleJson.Str(goal, "exit_uid", null);
                List<object> seals = SimpleJson.ChildArr(goal, "exit_seal_ids");
                if (seals != null) for (int k = 0; k < seals.Count; k++) { string s = seals[k] as string; if (s != null) def.ExitSealIds.Add(s); }
            }

            List<object> sources = SimpleJson.ChildArr(root, "echo_sources");
            if (sources != null) for (int k = 0; k < sources.Count; k++) { string s = sources[k] as string; if (s != null) def.EchoSources.Add(s); }

            List<object> timelines = SimpleJson.ChildArr(root, "echo_timelines");
            if (timelines != null)
            {
                for (int i = 0; i < timelines.Count; i++)
                {
                    Dictionary<string, object> td = SimpleJson.Obj(timelines[i]);
                    if (td == null) continue;
                    EchoTimeline tl = new EchoTimeline();
                    tl.Id = SimpleJson.Str(td, "id", null);
                    tl.Type = SimpleJson.Str(td, "type", null);
                    int[] from = IntPair(td, "from", 0, 0);
                    int[] to = IntPair(td, "to", 0, 0);
                    tl.FromX = from[0]; tl.FromY = from[1]; tl.ToX = to[0]; tl.ToY = to[1];
                    tl.TickStart = SimpleJson.Int(td, "tick_start", 0);
                    tl.TickEnd = SimpleJson.Int(td, "tick_end", 0);
                    tl.HoldAtEnd = SimpleJson.Bool(td, "hold_at_end", false);
                    List<object> zones = SimpleJson.ChildArr(td, "zones");
                    if (zones != null)
                    {
                        for (int z = 0; z < zones.Count; z++)
                        {
                            Dictionary<string, object> zd = SimpleJson.Obj(zones[z]);
                            if (zd == null) continue;
                            EchoZone zone = new EchoZone();
                            zone.MinCol = SimpleJson.Int(zd, "min_col", 0); zone.MaxCol = SimpleJson.Int(zd, "max_col", 0);
                            zone.MinRow = SimpleJson.Int(zd, "min_row", 0); zone.MaxRow = SimpleJson.Int(zd, "max_row", 0);
                            List<object> ticks = SimpleJson.ChildArr(zd, "active_ticks");
                            if (ticks != null && ticks.Count >= 2)
                            {
                                zone.ActiveFrom = (int)Math.Round(Convert.ToDouble(ticks[0]));
                                zone.ActiveTo = (int)Math.Round(Convert.ToDouble(ticks[1]));
                            }
                            tl.Zones.Add(zone);
                        }
                    }
                    def.EchoTimelines.Add(tl);
                }
            }

            List<object> shards = SimpleJson.ChildArr(root, "shards");
            if (shards != null) for (int k = 0; k < shards.Count; k++) { string s = shards[k] as string; if (s != null) def.Shards.Add(s); }

            List<object> hints = SimpleJson.ChildArr(root, "hints");
            if (hints != null)
                for (int i = 0; i < hints.Count; i++)
                {
                    Dictionary<string, object> hd = SimpleJson.Obj(hints[i]);
                    if (hd != null) def.Hints.Add(SimpleJson.Str(hd, "text", ""));
                }

            Dictionary<string, object> sol = SimpleJson.Child(root, "solution");
            List<object> steps = sol != null ? SimpleJson.ChildArr(sol, "steps") : null;
            if (steps != null)
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    Dictionary<string, object> sd = SimpleJson.Obj(steps[i]);
                    if (sd == null) continue;
                    SolutionStep st = new SolutionStep();
                    st.Run = SimpleJson.Int(sd, "run", 1);
                    st.Action = SimpleJson.Str(sd, "action", null);
                    int[] from = IntPair(sd, "from_cell", -1, -1);
                    st.FromCol = from[0]; st.FromRow = from[1];
                    st.ElevationDeg = SimpleJson.Int(sd, "elevation_deg", 0);
                    st.PowerPct = SimpleJson.Int(sd, "power_pct", 0);
                    st.TargetUid = SimpleJson.Str(sd, "target_uid", null);
                    def.Solution.Add(st);
                }
            }
            return def;
        }

        private static int[] ToPair(object o)
        {
            List<object> list = o as List<object>;
            if (list == null || list.Count < 2) return null;
            int[] p = new int[2];
            p[0] = (int)Math.Round(Convert.ToDouble(list[0]));
            p[1] = (int)Math.Round(Convert.ToDouble(list[1]));
            return p;
        }

        private static int[] IntPair(Dictionary<string, object> d, string key, int defX, int defY)
        {
            object v;
            if (d != null && d.TryGetValue(key, out v))
            {
                int[] p = ToPair(v);
                if (p != null) return p;
            }
            return new int[] { defX, defY };
        }
    }
}
