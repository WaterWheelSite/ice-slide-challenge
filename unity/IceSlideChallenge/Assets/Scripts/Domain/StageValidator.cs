using System.Collections.Generic;

namespace IceSlide.Domain
{
    /// <summary>stage-schema/1 validation rules (levels.md §3). Returns a list of error strings; empty = valid.</summary>
    public static class StageValidator
    {
        public static List<string> Validate(StageDef def)
        {
            List<string> e = new List<string>();
            if (def == null) { e.Add("stage is null"); return e; }
            e.AddRange(def.SchemaErrors);

            if (!IsStageId(def.Id)) e.Add("id must match LVL-<CC>-<NN>: " + (def.Id ?? "(null)"));
            if (def.Tile != SimConstants.Tile) e.Add("tile must be 96, got " + def.Tile);
            if (def.Cols <= 0 || def.Cols > 24) e.Add("cols must be 1..24, got " + def.Cols);
            if (def.Rows <= 0 || def.Rows > 11) e.Add("rows must be 1..11, got " + def.Rows);
            if (def.Terrain == null || def.Terrain.Length != def.Cols * def.Rows) e.Add("terrain array size does not match cols*rows");

            // objects
            Dictionary<string, int> index = new Dictionary<string, int>();
            int startCount = 0;
            for (int i = 0; i < def.Objects.Count; i++)
            {
                StageObject o = def.Objects[i];
                if (string.IsNullOrEmpty(o.Uid)) { e.Add("object " + i + " has no uid"); continue; }
                if (index.ContainsKey(o.Uid)) e.Add("duplicate uid: " + o.Uid);
                else index[o.Uid] = i;
                ObjectCategory c = StageKinds.CategoryOf(o.Kind);
                if (c == ObjectCategory.Other) e.Add("unknown object kind '" + o.Kind + "' on " + o.Uid);
                if (c == ObjectCategory.StartPad) startCount++;
                if (o.X < 0 || o.X >= def.Cols || o.Y < 0 || o.Y >= def.Rows)
                    e.Add("object out of bounds: " + o.Uid);
                if (StageKinds.IsFloorMounted(c))
                {
                    TerrainKind below = def.TerrainAt(o.X, o.Y + 1);
                    if (!StageKinds.IsFloorTile(below))
                        e.Add("floor-mounted object " + o.Uid + " must sit in the air cell directly above a floor tile");
                    if (c == ObjectCategory.StartPad && below != TerrainKind.GripFloor)
                        e.Add("start pad " + o.Uid + " must be above a grip tile (g)");
                }
            }
            if (startCount != 1) e.Add("stage must have exactly one start_pad, found " + startCount);

            // goal
            int exitIdx = def.ObjectIndex(def.ExitUid);
            if (exitIdx < 0) e.Add("goal.exit_uid does not resolve: " + (def.ExitUid ?? "(null)"));
            else
            {
                StageObject ex = def.Objects[exitIdx];
                if (StageKinds.CategoryOf(ex.Kind) != ObjectCategory.ExitCrystal) e.Add("goal.exit_uid must reference an exit_crystal");
                if (ex.PadCells != null && ex.PadCells.Count > 0)
                {
                    for (int k = 0; k < ex.PadCells.Count; k++)
                    {
                        Cell pc = ex.PadCells[k];
                        if (def.TerrainAt(pc.X, pc.Y) != TerrainKind.GripFloor) e.Add("exit pad cell (" + pc.X + "," + pc.Y + ") must be a grip tile (g)");
                    }
                }
                else e.Add("exit " + ex.Uid + " must declare pad_cells");
            }
            for (int k = 0; k < def.ExitSealIds.Count; k++)
            {
                int si = def.ObjectIndex(def.ExitSealIds[k]);
                if (si < 0) { e.Add("exit seal does not resolve: " + def.ExitSealIds[k]); continue; }
                ObjectCategory sc = StageKinds.CategoryOf(def.Objects[si].Kind);
                if (sc != ObjectCategory.RuneSwitch && sc != ObjectCategory.PressurePlate)
                    e.Add("exit seal " + def.ExitSealIds[k] + " must be a rune_switch or pressure_plate");
            }

            // echo sources
            if (def.EchoSources.Count > SimConstants.EchoCapacity) e.Add("echo_sources must be <= " + SimConstants.EchoCapacity + ", got " + def.EchoSources.Count);
            for (int k = 0; k < def.EchoSources.Count; k++)
            {
                int si = def.ObjectIndex(def.EchoSources[k]);
                if (si < 0) { e.Add("echo source does not resolve: " + def.EchoSources[k]); continue; }
                if (!StageKinds.IsEchoSource(StageKinds.CategoryOf(def.Objects[si].Kind))) e.Add("echo source " + def.EchoSources[k] + " must be a memory_slab or echo fountain");
            }

            // timelines
            for (int k = 0; k < def.EchoTimelines.Count; k++)
            {
                EchoTimeline tl = def.EchoTimelines[k];
                if (string.IsNullOrEmpty(tl.Id)) e.Add("echo timeline " + k + " has no id");
                if (tl.TickEnd <= tl.TickStart) e.Add("echo timeline " + tl.Id + " tick_end must be > tick_start");
                if (tl.TickEnd > SimConstants.MaxRunTicks) e.Add("echo timeline " + tl.Id + " exceeds " + SimConstants.MaxRunTicks + " ticks");
            }
            for (int i = 0; i < def.Objects.Count; i++)
            {
                ObjectCategory c = StageKinds.CategoryOf(def.Objects[i].Kind);
                if (StageKinds.IsFountain(c) && def.TimelineById(def.Objects[i].TimelineId) == null)
                    e.Add("fountain " + def.Objects[i].Uid + " timeline does not resolve: " + (def.Objects[i].TimelineId ?? "(null)"));
            }

            // shards
            if (def.Shards.Count != 3) e.Add("stage must list exactly 3 shards, got " + def.Shards.Count);
            for (int k = 0; k < def.Shards.Count; k++)
            {
                int si = def.ObjectIndex(def.Shards[k]);
                if (si < 0) { e.Add("shard does not resolve: " + def.Shards[k]); continue; }
                if (StageKinds.CategoryOf(def.Objects[si].Kind) != ObjectCategory.EchoShard) e.Add("shard " + def.Shards[k] + " must reference an echo_shard object");
            }

            // hints + solution
            if (def.Hints.Count != 3) e.Add("stage must have exactly 3 hint tiers, got " + def.Hints.Count);
            if (def.Solution.Count == 0) e.Add("stage must define solution.steps");
            for (int k = 0; k < def.Solution.Count; k++)
            {
                SolutionStep st = def.Solution[k];
                if (st.Action == "launch")
                {
                    if (st.ElevationDeg < 0 || st.ElevationDeg > 180) e.Add("solution step " + k + ": elevation must be 0..180");
                    if (st.PowerPct < 0 || st.PowerPct > 100) e.Add("solution step " + k + ": power must be 0..100");
                }
                else if (st.Action == "arm" || st.Action == "toggle")
                {
                    if (string.IsNullOrEmpty(st.TargetUid) || def.ObjectIndex(st.TargetUid) < 0)
                        e.Add("solution step " + k + ": target_uid does not resolve");
                }
                else e.Add("solution step " + k + ": unknown action '" + (st.Action ?? "(null)") + "'");
            }
            return e;
        }

        private static bool IsStageId(string id)
        {
            if (string.IsNullOrEmpty(id) || id.Length != 9) return false;
            if (!(id.StartsWith("LVL-") && id[6] == '-')) return false;
            for (int i = 4; i < 6; i++) if (id[i] < '0' || id[i] > '9') return false;
            for (int i = 7; i < 9; i++) if (id[i] < '0' || id[i] > '9') return false;
            return true;
        }

        /// <summary>Object kinds accepted by the schema but not yet simulated in the M0 prototype runtime.
        /// M0 build gate v2: moving blocks, rotating platforms, frozen waterfalls, echo bridges/doors and collapsing
        /// bridges are simulated; only the standalone avalanche_zone object kind remains inert (zones live on timelines).</summary>
        public static List<string> PrototypeUnsupportedKinds(StageDef def)
        {
            List<string> list = new List<string>();
            for (int i = 0; i < def.Objects.Count; i++)
            {
                ObjectCategory c = StageKinds.CategoryOf(def.Objects[i].Kind);
                if (c == ObjectCategory.AvalancheZone)
                {
                    string k = def.Objects[i].Kind;
                    if (!list.Contains(k)) list.Add(k);
                }
            }
            return list;
        }
    }
}
