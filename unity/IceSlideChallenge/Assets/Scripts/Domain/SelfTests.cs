using System;
using System.Collections.Generic;

namespace IceSlide.Domain
{
    public class CheckResult
    {
        public string Name;
        public bool Passed;
        public string Detail;
    }

    /// <summary>Pure-C# rule checks for the deterministic core. Shared by the headless harness and (optionally) Unity EditMode tests.</summary>
    public static class SelfTests
    {
        public static List<CheckResult> RunAll()
        {
            List<CheckResult> results = new List<CheckResult>();
            Run(results, "fix_point_math", CheckFixMath);
            Run(results, "launch_direction_table", CheckDirection);
            Run(results, "flat_ice_no_decel_and_determinism", CheckFlatIceDeterminism);
            Run(results, "grip_stop_and_sealed_exit", CheckGripStop);
            Run(results, "slow_snow_rest_safe_return", CheckSlowSnow);
            Run(results, "ice_wall_elastic_reflection", CheckElasticWall);
            Run(results, "rune_latch_and_exit_win", CheckRuneWin);
            Run(results, "ice_barrier_threshold", CheckBarrier);
            Run(results, "echo_record_arm_hold_win", CheckEchoRecordArmHold);
            Run(results, "rock_catch_safe_return", CheckRockCatch);
            Run(results, "timeout_safe_return", CheckTimeout);
            Run(results, "undo_and_restart", CheckUndoRestart);
            Run(results, "avalanche_zone_timing", CheckAvalancheTiming);
            Run(results, "frozen_waterfall_gate", CheckFrozenWaterfall);
            Run(results, "echo_bridge_solid_while_echo_overlaps", CheckEchoBridge);
            Run(results, "echo_door_sockets", CheckEchoDoor);
            Run(results, "collapsing_bridge_countdown", CheckCollapsingBridge);
            Run(results, "moving_block_rune_clears_lane", CheckMovingBlock);
            Run(results, "boost_accel_and_speed_cap", CheckBoostCap);
            return results;
        }

        private static void Run(List<CheckResult> list, string name, Func<string> test)
        {
            CheckResult r = new CheckResult();
            r.Name = name;
            try
            {
                string err = test();
                r.Passed = err == null;
                r.Detail = err == null ? "ok" : err;
            }
            catch (Exception ex)
            {
                r.Passed = false;
                r.Detail = "exception: " + ex.Message;
            }
            list.Add(r);
        }

        // ------------------------------------------------------------------ helpers

        private static string Dots(int n) { return new string('.', n); }
        private static string All(char c) { return new string(c, 24); }

        private static StageObject O(string uid, string kind, int x, int y)
        {
            StageObject o = new StageObject();
            o.Uid = uid; o.Kind = kind; o.X = x; o.Y = y;
            return o;
        }

        private static StageObject Exit(string uid, int x, int y, params int[] padXy)
        {
            StageObject o = O(uid, StageKinds.ExitCrystal, x, y);
            for (int i = 0; i + 1 < padXy.Length; i += 2) o.PadCells.Add(new Cell(padXy[i], padXy[i + 1]));
            return o;
        }

        private static List<StageObject> BasicObjs(int startX, int startY, StageObject exit, params StageObject[] extra)
        {
            List<StageObject> objs = new List<StageObject>();
            objs.Add(O("start", StageKinds.StartPad, startX, startY));
            objs.Add(exit);
            objs.Add(O("shard_a", StageKinds.EchoShard, 3, 7));
            objs.Add(O("shard_b", StageKinds.EchoShard, 4, 7));
            objs.Add(O("shard_c", StageKinds.EchoShard, 5, 7));
            for (int i = 0; i < extra.Length; i++) objs.Add(extra[i]);
            return objs;
        }

        private static StageDef Make(string[] rows, List<StageObject> objs, string exitUid, string[] seals, string[] shards)
        {
            StageDef d = new StageDef();
            d.Id = "LVL-09-01"; d.Chapter = "CH-09"; d.Title = "selftest"; d.Tier = "Standard"; d.Type = "Standard";
            d.Rows = rows.Length; d.Cols = rows[0].Length; d.Tile = 96;
            d.Terrain = new TerrainKind[d.Cols * d.Rows];
            for (int r = 0; r < d.Rows; r++)
            {
                for (int c = 0; c < d.Cols; c++)
                {
                    TerrainKind k;
                    StageKinds.ParseTerrain(rows[r][c], out k);
                    d.Terrain[c + r * d.Cols] = k;
                }
            }
            d.Objects.AddRange(objs);
            d.ExitUid = exitUid;
            for (int i = 0; i < seals.Length; i++) d.ExitSealIds.Add(seals[i]);
            for (int i = 0; i < shards.Length; i++) d.Shards.Add(shards[i]);
            d.Hints.Add("h1"); d.Hints.Add("h2"); d.Hints.Add("h3");
            return d;
        }

        private static string[] FlatRows(string floorRow)
        {
            string[] rows = new string[11];
            for (int r = 0; r < 8; r++) rows[r] = Dots(24);
            rows[8] = floorRow; rows[9] = All('#'); rows[10] = All('#');
            return rows;
        }

        private static string[] Sh3() { return new string[] { "shard_a", "shard_b", "shard_c" }; }
        private static string[] None() { return new string[0]; }

        // ------------------------------------------------------------------ fixtures

        private static string CheckFixMath()
        {
            Fix four = Fix.Sqrt(Fix.FromInt(4));
            if (four != Fix.FromInt(2)) return "sqrt(4)=" + four.ToDouble();
            Fix two = Fix.Sqrt(Fix.FromInt(2));
            if (Math.Abs(two.Raw - 92682) > 1) return "sqrt(2) raw=" + two.Raw;
            Vec2 v = new Vec2(Fix.FromInt(300), Fix.FromInt(400));
            Fix len = Vec2.Length(v);
            if (Math.Abs(len.Raw - (500 << Fix.Shift)) > 2) return "len(300,400)=" + len.ToDouble();
            long sq = Vec2.DotLong(new Vec2(Fix.FromInt(1500), Fix.Zero), new Vec2(Fix.FromInt(1500), Fix.Zero));
            long maxSq = ((long)1500 * 1500) << Fix.Shift;
            if (sq != maxSq) return "DotLong mismatch " + sq + " vs " + maxSq;
            if (Fix.Isqrt(123456789) != Fix.Isqrt(123456789)) return "isqrt not deterministic";
            Fix mul = Fix.FromInt(3) * Fix.FromInt(7);
            if (mul != Fix.FromInt(21)) return "mul 3*7=" + mul.ToDouble();
            return null;
        }

        private static string CheckDirection()
        {
            Fix dx, dy;
            StageSimulation.Direction(0, out dx, out dy);
            if (dx != Fix.One || dy != Fix.Zero) return "dir 0";
            StageSimulation.Direction(90, out dx, out dy);
            if (dx != Fix.Zero || dy != -Fix.One) return "dir 90";
            StageSimulation.Direction(180, out dx, out dy);
            if (dx != -Fix.One || dy != Fix.Zero) return "dir 180";
            StageSimulation.Direction(60, out dx, out dy);
            if (Math.Abs(dx.Raw - 32768) > 1 || Math.Abs(dy.Raw + 56756) > 2) return "dir 60 dx=" + dx.Raw + " dy=" + dy.Raw;
            return null;
        }

        private static string CheckFlatIceDeterminism()
        {
            string floor = "#g" + new string('i', 19) + "g" + "i" + "#";
            List<StageObject> objs = BasicObjs(1, 7, Exit("exit", 21, 7, 21, 8));
            StageDef d = Make(FlatRows(floor), objs, "exit", None(), Sh3());

            StageSimulation a = new StageSimulation(d);
            if (!a.Launch(0, 50)) return "launch rejected";
            for (int k = 0; k < 60; k++) a.TickRun();
            if (!a.RunActive) return "run ended early: " + a.LastRunEnd;
            Fix sp = Vec2.Length(a.NivoVel);
            if (Math.Abs(sp.ToDouble() - 800.0) > 2.0) return "speed drift " + sp.ToDouble();
            List<Vec2> pa = new List<Vec2>(a.Trajectory);

            StageSimulation b = new StageSimulation(d);
            b.Launch(0, 50);
            for (int k = 0; k < 60; k++) b.TickRun();
            List<Vec2> pb = new List<Vec2>(b.Trajectory);
            if (pa.Count != pb.Count) return "trajectory length mismatch";
            for (int i = 0; i < pa.Count; i++)
                if (pa[i].X.Raw != pb[i].X.Raw || pa[i].Y.Raw != pb[i].Y.Raw) return "non-deterministic at sample " + i;
            return null;
        }

        private static string CheckGripStop()
        {
            string floor = "#g" + new string('i', 7) + "g" + new string('i', 13) + "#";
            List<StageObject> objs = BasicObjs(1, 7, Exit("exit", 9, 7, 9, 8), O("rune_b", StageKinds.RuneSwitch, 15, 7));
            StageDef d = Make(FlatRows(floor), objs, "exit", new string[] { "rune_b" }, Sh3());
            StageSimulation sim = new StageSimulation(d);
            sim.Launch(0, 30);
            RunSummary s = sim.RunToEnd();
            if (s == null) return "no summary";
            if (s.EndKind != RunEndKind.Gripped) return "end=" + s.EndKind + " tick=" + s.EndTick;
            if (sim.LastGripTileX != 9) return "grip tile=" + sim.LastGripTileX;
            double x = sim.NivoPos.X.ToDouble();
            if (x < 864.0 || x > 905.0) return "stop x=" + x;
            if (!s.SealedNudge) return "expected sealed nudge at exit pad";
            if (s.Won) return "should not win without rune seal";
            return null;
        }

        private static string CheckSlowSnow()
        {
            string floor = "#g" + new string('i', 3) + new string('s', 8) + new string('i', 7) + "g" + new string('i', 2) + "#";
            List<StageObject> objs = BasicObjs(1, 7, Exit("exit", 20, 7, 20, 8));
            StageDef d = Make(FlatRows(floor), objs, "exit", None(), Sh3());
            StageSimulation sim = new StageSimulation(d);
            Vec2 start = sim.NivoPos;
            sim.Launch(0, 30);
            RunSummary s = sim.RunToEnd();
            if (s == null) return "no summary";
            if (s.EndKind != RunEndKind.Stalled) return "end=" + s.EndKind + " tick=" + s.EndTick;
            if (sim.NivoPos.X.Raw != start.X.Raw || sim.NivoPos.Y.Raw != start.Y.Raw) return "not returned to last grip";
            if (sim.LastGripTileX != 1) return "grip tile changed to " + sim.LastGripTileX;
            return null;
        }

        private static string CheckElasticWall()
        {
            string[] rows = new string[11];
            for (int r = 0; r < 4; r++) rows[r] = Dots(24);
            for (int r = 4; r < 8; r++) rows[r] = Dots(12) + "I" + Dots(11);
            rows[8] = "#g" + new string('i', 19) + "g" + "i" + "#";
            rows[9] = All('#'); rows[10] = All('#');
            List<StageObject> objs = BasicObjs(1, 7, Exit("exit", 21, 7, 21, 8), O("rune_b", StageKinds.RuneSwitch, 15, 7));
            StageDef d = Make(rows, objs, "exit", new string[] { "rune_b" }, Sh3());
            StageSimulation sim = new StageSimulation(d);
            sim.Launch(0, 40);
            int bounceTick = -1; double bounceSpeed = 0;
            for (int k = 0; k < 200 && sim.RunActive; k++)
            {
                sim.TickRun();
                if (bounceTick < 0 && sim.NivoVel.X.Raw < 0 && sim.RunActive)
                {
                    bounceTick = k;
                    bounceSpeed = Vec2.Length(sim.NivoVel).ToDouble();
                }
            }
            if (bounceTick < 0) return "no bounce observed (end=" + sim.LastRunEnd + ")";
            if (Math.Abs(bounceSpeed - 710.0) > 3.0) return "bounce speed " + bounceSpeed;
            return null;
        }

        private static string CheckRuneWin()
        {
            string floor = "#g" + new string('i', 7) + "g" + new string('i', 13) + "#";
            List<StageObject> objs = BasicObjs(1, 7, Exit("exit", 9, 7, 9, 8), O("rune_a", StageKinds.RuneSwitch, 5, 7));
            StageDef d = Make(FlatRows(floor), objs, "exit", new string[] { "rune_a" }, Sh3());
            StageSimulation sim = new StageSimulation(d);
            sim.Launch(0, 30);
            RunSummary s = sim.RunToEnd();
            if (s == null) return "no summary";
            if (s.EndKind != RunEndKind.Win) return "end=" + s.EndKind;
            if (!s.ExitSealsMet) return "seals not met";
            if (!s.RunesLit.Contains("rune_a")) return "rune not lit";
            if (!sim.StageComplete) return "stage not complete";
            // The exit cell is the air cell above the pad; overlap uses the cell rect expanded by the 26 px radius,
            // so the win can register a few ticks before the grip stop.
            if (s.EndTick < 55 || s.EndTick > 85) return "unexpected end tick " + s.EndTick;
            return null;
        }

        private static StageDef BarrierStage()
        {
            string floor = "#g" + new string('i', 18) + "g" + new string('i', 2) + "#";
            List<StageObject> objs = BasicObjs(1, 7, Exit("exit", 20, 7, 20, 8), O("bar_x", StageKinds.IceBarrier, 8, 7));
            return Make(FlatRows(floor), objs, "exit", None(), Sh3());
        }

        private static string CheckBarrier()
        {
            StageDef d = BarrierStage();
            StageSimulation fast = new StageSimulation(d);
            fast.Launch(0, 30);
            RunSummary s = fast.RunToEnd();
            if (s == null) return "no summary";
            if (!s.BarriersBroken.Contains("bar_x")) return "barrier did not break at 620 px/s (end=" + s.EndKind + ")";
            if (s.EndKind != RunEndKind.Win) return "fast run end=" + s.EndKind + " tick=" + s.EndTick;

            StageSimulation slow = new StageSimulation(d);
            slow.Launch(0, 0);
            RunSummary s2 = slow.RunToEnd();
            if (s2 == null) return "no slow summary";
            if (slow.IsBarrierBroken("bar_x")) return "barrier broke at 350 px/s";
            if (s2.EndKind != RunEndKind.Gripped) return "slow run end=" + s2.EndKind;
            if (slow.LastGripTileX != 1) return "expected bounce back to start pad, got tile " + slow.LastGripTileX;
            return null;
        }

        private static StageDef EchoStage()
        {
            string[] rows = new string[11];
            for (int r = 0; r < 6; r++) rows[r] = Dots(24);
            rows[6] = Dots(10) + "iggii" + Dots(9);
            rows[7] = Dots(10) + "#####" + Dots(9);
            rows[8] = "#giiig" + new string('i', 17) + "#";
            rows[9] = All('#'); rows[10] = All('#');
            List<StageObject> objs = new List<StageObject>();
            objs.Add(O("start", StageKinds.StartPad, 1, 7));
            objs.Add(O("slab_a", StageKinds.MemorySlab, 3, 7));
            objs.Add(O("plate_a", StageKinds.PressurePlate, 5, 7));
            objs.Add(Exit("exit", 11, 5, 11, 6, 12, 6));
            objs.Add(O("shard_a", StageKinds.EchoShard, 2, 7));
            objs.Add(O("shard_b", StageKinds.EchoShard, 13, 5));
            objs.Add(O("shard_c", StageKinds.EchoShard, 20, 7));
            StageDef d = Make(rows, objs, "exit", new string[] { "plate_a" }, Sh3());
            d.EchoSources.Add("slab_a");
            return d;
        }

        private static string CheckEchoRecordArmHold()
        {
            StageDef d = EchoStage();
            StageSimulation sim = new StageSimulation(d);
            sim.Launch(0, 30);
            RunSummary s1 = sim.RunToEnd();
            if (s1 == null) return "no run 1 summary";
            if (s1.EndKind != RunEndKind.Gripped) return "run1 end=" + s1.EndKind;
            if (sim.LastGripTileX != 5) return "run1 grip tile=" + sim.LastGripTileX;
            if (!s1.RecordingsStored.Contains("slab_a")) return "slab did not record";
            if (!sim.HasRecording("slab_a")) return "recording flag false";
            if (!sim.ToggleArm("slab_a")) return "arm rejected";
            if (!sim.IsArmed("slab_a")) return "not armed";
            if (!sim.Launch(60, 100)) return "run2 launch rejected";
            RunSummary s2 = sim.RunToEnd();
            if (s2 == null) return "no run 2 summary";
            if (s2.EndKind != RunEndKind.Win) return "run2 end=" + s2.EndKind + " tick=" + s2.EndTick + " seals=" + s2.ExitSealsMet;
            if (!s2.EchoesStarted.Contains("slab_a")) return "echo not started";
            if (!s2.PlatesHeld.Contains("plate_a")) return "plate not held at exit tick";
            if (!sim.StageComplete) return "stage not complete";
            return null;
        }

        private static string CheckRockCatch()
        {
            string[] rows = new string[11];
            for (int r = 0; r < 4; r++) rows[r] = Dots(24);
            for (int r = 4; r < 8; r++) rows[r] = Dots(9) + "#" + Dots(14);
            rows[8] = "#g" + new string('i', 7) + "#" + new string('i', 10) + "g" + "ii" + "#";
            rows[9] = All('#'); rows[10] = All('#');
            List<StageObject> objs = BasicObjs(1, 7, Exit("exit", 20, 7, 20, 8));
            StageDef d = Make(rows, objs, "exit", None(), Sh3());
            StageSimulation sim = new StageSimulation(d);
            Vec2 start = sim.NivoPos;
            sim.Launch(0, 30);
            RunSummary s = sim.RunToEnd();
            if (s == null) return "no summary";
            if (s.EndKind != RunEndKind.Catch) return "end=" + s.EndKind + " tick=" + s.EndTick;
            if (sim.NivoPos.X.Raw != start.X.Raw || sim.NivoPos.Y.Raw != start.Y.Raw) return "not returned to last grip";
            if (sim.LastGripTileX != 1) return "grip tile=" + sim.LastGripTileX;
            return null;
        }

        private static string CheckTimeout()
        {
            // Floating start ledge at row 6 (no grip tiles in the corridor below); the ball drops into a
            // grip-free ice corridor with elastic side walls and bounces until the 1440-tick timeout.
            string[] rows = new string[11];
            for (int r = 0; r < 3; r++) rows[r] = Dots(24);
            for (int r = 3; r < 6; r++) rows[r] = "I" + Dots(22) + "I";
            rows[6] = "I" + "gii" + Dots(16) + "g" + Dots(2) + "I";
            rows[7] = "I" + Dots(22) + "I";
            rows[8] = "I" + Dots(22) + "I";
            rows[9] = All('i');
            rows[10] = All('#');
            List<StageObject> objs = new List<StageObject>();
            objs.Add(O("start", StageKinds.StartPad, 1, 5));
            objs.Add(Exit("exit", 20, 5, 20, 6));
            objs.Add(O("shard_a", StageKinds.EchoShard, 2, 5));
            objs.Add(O("shard_b", StageKinds.EchoShard, 3, 5));
            objs.Add(O("shard_c", StageKinds.EchoShard, 10, 8));
            StageDef d = Make(rows, objs, "exit", None(), Sh3());
            StageSimulation sim = new StageSimulation(d);
            Vec2 start = sim.NivoPos;
            sim.Launch(0, 0);
            RunSummary s = sim.RunToEnd();
            if (s == null) return "no summary";
            if (s.EndKind != RunEndKind.Timeout) return "end=" + s.EndKind + " tick=" + s.EndTick;
            if (s.EndTick != SimConstants.MaxRunTicks - 1) return "end tick=" + s.EndTick;
            if (sim.NivoPos.X.Raw != start.X.Raw || sim.NivoPos.Y.Raw != start.Y.Raw) return "not returned to last grip";
            return null;
        }

        private static string CheckUndoRestart()
        {
            StageDef d = EchoStage();
            StageSimulation sim = new StageSimulation(d);
            sim.Launch(0, 30);
            sim.RunToEnd();
            if (!sim.HasRecording("slab_a")) return "setup: no recording";
            if (!sim.Undo()) return "undo rejected";
            if (sim.HasRecording("slab_a")) return "undo did not clear recording";
            if (sim.CanUndo) return "undo stack not empty after single undo";
            sim.Launch(0, 30);
            sim.RunToEnd();
            if (!sim.ToggleArm("slab_a")) return "arm failed";
            sim.Reset();
            if (sim.IsArmed("slab_a")) return "restart did not clear arm";
            if (sim.HasRecording("slab_a")) return "restart did not clear recording";
            if (sim.ArmedCount != 0) return "armed count " + sim.ArmedCount;
            return null;
        }

        private static StageDef AvalancheStage(int from, int to)
        {
            string[] rows = new string[11];
            for (int r = 0; r < 4; r++) rows[r] = Dots(24);
            for (int r = 4; r < 8; r++) rows[r] = "#" + Dots(22) + "#";
            rows[8] = "#g" + new string('i', 18) + "g" + "ii" + "#";
            rows[9] = All('#'); rows[10] = All('#');
            List<StageObject> objs = BasicObjs(1, 7, Exit("exit", 20, 7, 20, 8));
            StageObject f = O("fountain_ava", StageKinds.FountainAvalanche, 12, 7);
            f.TimelineId = "ECHO-T1"; f.Trigger = "launch";
            objs.Add(f);
            StageDef d = Make(rows, objs, "exit", None(), Sh3());
            d.EchoSources.Add("fountain_ava");
            EchoTimeline tl = new EchoTimeline();
            tl.Id = "ECHO-T1"; tl.Type = "avalanche"; tl.FromX = 0; tl.FromY = 0; tl.ToX = 0; tl.ToY = 0;
            tl.TickStart = 0; tl.TickEnd = 60; tl.HoldAtEnd = false;
            EchoZone z = new EchoZone();
            z.MinCol = 8; z.MaxCol = 10; z.MinRow = 7; z.MaxRow = 8; z.ActiveFrom = from; z.ActiveTo = to;
            tl.Zones.Add(z);
            d.EchoTimelines.Add(tl);
            return d;
        }

        private static string CheckAvalancheTiming()
        {
            StageSimulation caught = new StageSimulation(AvalancheStage(50, 80));
            if (!caught.ToggleArm("fountain_ava")) return "arm rejected";
            caught.Launch(0, 30);
            RunSummary s1 = caught.RunToEnd();
            if (s1 == null) return "no summary A";
            if (s1.EndKind != RunEndKind.Catch) return "early sweep should catch, end=" + s1.EndKind + " tick=" + s1.EndTick;

            StageSimulation safe = new StageSimulation(AvalancheStage(100, 120));
            if (!safe.ToggleArm("fountain_ava")) return "arm rejected B";
            safe.Launch(0, 30);
            RunSummary s2 = safe.RunToEnd();
            if (s2 == null) return "no summary B";
            if (s2.EndKind != RunEndKind.Win) return "late sweep should allow win, end=" + s2.EndKind + " tick=" + s2.EndTick;
            if (!s2.EchoesStarted.Contains("fountain_ava")) return "avalanche echo not started";
            return null;
        }

        // ------------------------------------------------------------------ device fixtures (M0 build gate v2)

        private static string CheckFrozenWaterfall()
        {
            string floor = "#g" + new string('i', 12) + "g" + new string('i', 8) + "#";
            // open gate: rune on the path melts the waterfall before Nivo arrives
            List<StageObject> objsA = BasicObjs(1, 7, Exit("exit", 14, 7, 14, 8), O("rune_w", StageKinds.RuneSwitch, 4, 7));
            StageObject wA = O("fall_w", StageKinds.FrozenWaterfall, 8, 6);
            wA.Cells.Add(new Cell(8, 6)); wA.Cells.Add(new Cell(8, 7)); wA.LinkedSwitch = "rune_w";
            objsA.Add(wA);
            StageDef dA = Make(FlatRows(floor), objsA, "exit", new string[] { "rune_w" }, Sh3());
            StageSimulation a = new StageSimulation(dA);
            a.Launch(0, 30);
            RunSummary sA = a.RunToEnd();
            if (sA == null) return "no summary A";
            if (sA.EndKind != RunEndKind.Win) return "gate open: end=" + sA.EndKind + " tick=" + sA.EndTick;
            if (!sA.RunesLit.Contains("rune_w")) return "rune_w not lit";

            // closed gate: rune out of reach, waterfall stays frozen and deflects Nivo back to the start pad
            List<StageObject> objsB = BasicObjs(1, 7, Exit("exit", 14, 7, 14, 8), O("rune_w", StageKinds.RuneSwitch, 20, 7));
            StageObject wB = O("fall_w", StageKinds.FrozenWaterfall, 8, 6);
            wB.Cells.Add(new Cell(8, 6)); wB.Cells.Add(new Cell(8, 7)); wB.LinkedSwitch = "rune_w";
            objsB.Add(wB);
            StageDef dB = Make(FlatRows(floor), objsB, "exit", new string[] { "rune_w" }, Sh3());
            StageSimulation b = new StageSimulation(dB);
            b.Launch(0, 30);
            RunSummary sB = b.RunToEnd();
            if (sB == null) return "no summary B";
            if (sB.EndKind != RunEndKind.Gripped) return "gate closed: end=" + sB.EndKind + " tick=" + sB.EndTick;
            if (b.LastGripTileX != 1) return "gate closed: expected bounce back to start pad, tile " + b.LastGripTileX;
            if (sB.Won) return "gate closed: should not win";
            return null;
        }

        private static StageDef EchoBridgeStage()
        {
            string[] rows = new string[11];
            for (int r = 0; r < 8; r++) rows[r] = Dots(24);
            rows[8] = "#g" + new string('i', 7) + ".." + "ii" + "g" + new string('i', 9) + "#";
            rows[9] = All('#'); rows[10] = All('#');
            List<StageObject> objs = new List<StageObject>();
            objs.Add(O("start", StageKinds.StartPad, 1, 7));
            StageObject f = O("fountain_elk", StageKinds.FountainElk, 5, 7);
            f.TimelineId = "ECHO-T2"; f.Trigger = "launch";
            objs.Add(f);
            StageObject br = O("bridge_elk", StageKinds.EchoBridge, 9, 8);
            br.Cells.Add(new Cell(9, 8)); br.Cells.Add(new Cell(10, 8));
            objs.Add(br);
            objs.Add(Exit("exit", 13, 7, 13, 8));
            objs.Add(O("shard_a", StageKinds.EchoShard, 2, 7));
            objs.Add(O("shard_b", StageKinds.EchoShard, 3, 7));
            objs.Add(O("shard_c", StageKinds.EchoShard, 6, 7));
            StageDef d = Make(rows, objs, "exit", None(), Sh3());
            d.EchoSources.Add("fountain_elk");
            EchoTimeline tl = new EchoTimeline();
            tl.Id = "ECHO-T2"; tl.Type = "elk"; tl.FromX = 576; tl.FromY = 742; tl.ToX = 1248; tl.ToY = 742;
            tl.TickStart = 0; tl.TickEnd = 240; tl.HoldAtEnd = false;
            d.EchoTimelines.Add(tl);
            return d;
        }

        private static string CheckEchoBridge()
        {
            StageDef d = EchoBridgeStage();
            StageSimulation off = new StageSimulation(d);
            off.Launch(0, 0);
            RunSummary s1 = off.RunToEnd();
            if (s1 == null) return "no summary (unarmed)";
            if (s1.EndKind != RunEndKind.Catch) return "unarmed bridge should catch in the gap, end=" + s1.EndKind + " tick=" + s1.EndTick;

            StageSimulation on = new StageSimulation(d);
            if (!on.ToggleArm("fountain_elk")) return "arm rejected";
            on.Launch(0, 0);
            RunSummary s2 = on.RunToEnd();
            if (s2 == null) return "no summary (armed)";
            if (s2.EndKind != RunEndKind.Win) return "armed elk bridge should allow win, end=" + s2.EndKind + " tick=" + s2.EndTick;
            if (!s2.EchoesStarted.Contains("fountain_elk")) return "elk echo not started";
            return null;
        }

        private static StageDef EchoDoorStage(string socketUid)
        {
            string floor = "#g" + new string('i', 11) + "g" + new string('i', 9) + "#";
            List<StageObject> objs = new List<StageObject>();
            objs.Add(O("start", StageKinds.StartPad, 1, 7));
            if (socketUid == "plate_r") objs.Add(O("plate_r", StageKinds.PressurePlate, 4, 7));
            else objs.Add(O("rune_a", StageKinds.RuneSwitch, 4, 7));
            StageObject door = O("door_d", StageKinds.EchoDoor, 9, 7);
            door.Cells.Add(new Cell(9, 7));
            door.Sockets.Add(socketUid);
            objs.Add(door);
            objs.Add(Exit("exit", 13, 7, 13, 8));
            objs.Add(O("shard_a", StageKinds.EchoShard, 2, 7));
            objs.Add(O("shard_b", StageKinds.EchoShard, 3, 7));
            objs.Add(O("shard_c", StageKinds.EchoShard, 5, 7));
            return Make(FlatRows(floor), objs, "exit", None(), Sh3());
        }

        private static string CheckEchoDoor()
        {
            // momentary plate socket: door is only open while Nivo stands on the plate, so the far door deflects him
            StageSimulation a = new StageSimulation(EchoDoorStage("plate_r"));
            a.Launch(0, 0);
            RunSummary sA = a.RunToEnd();
            if (sA == null) return "no summary A";
            if (sA.EndKind != RunEndKind.Gripped) return "plate-socket door: end=" + sA.EndKind + " tick=" + sA.EndTick;
            if (a.LastGripTileX != 1) return "plate-socket door: expected bounce back to start pad, tile " + a.LastGripTileX;
            if (sA.Won) return "plate-socket door: should not win";

            // latching rune socket: opens the door for the rest of the run
            StageSimulation b = new StageSimulation(EchoDoorStage("rune_a"));
            b.Launch(0, 0);
            RunSummary sB = b.RunToEnd();
            if (sB == null) return "no summary B";
            if (sB.EndKind != RunEndKind.Win) return "rune-socket door: end=" + sB.EndKind + " tick=" + sB.EndTick;
            if (!sB.RunesLit.Contains("rune_a")) return "rune_a not lit";
            return null;
        }

        private static StageDef CollapsingStage()
        {
            // 5-cell collapsing span: cols 7..11 (x 672..1152), left floor ends col 6, right floor starts col 12
            string floor = "#g" + new string('i', 5) + "....." + new string('i', 2) + "g" + new string('i', 8) + "#";
            List<StageObject> objs = new List<StageObject>();
            objs.Add(O("start", StageKinds.StartPad, 1, 7));
            StageObject br = O("bridge_c", StageKinds.CollapsingBridge, 7, 8);
            br.Cells.Add(new Cell(7, 8)); br.Cells.Add(new Cell(8, 8)); br.Cells.Add(new Cell(9, 8));
            br.Cells.Add(new Cell(10, 8)); br.Cells.Add(new Cell(11, 8));
            objs.Add(br);
            objs.Add(Exit("exit", 14, 7, 14, 8));
            objs.Add(O("shard_a", StageKinds.EchoShard, 2, 7));
            objs.Add(O("shard_b", StageKinds.EchoShard, 3, 7));
            objs.Add(O("shard_c", StageKinds.EchoShard, 4, 7));
            return Make(FlatRows(floor), objs, "exit", None(), Sh3());
        }

        private static string CheckCollapsingBridge()
        {
            StageDef d = CollapsingStage();
            StageSimulation fast = new StageSimulation(d);
            fast.Launch(0, 40);
            RunSummary sA = fast.RunToEnd();
            if (sA == null) return "no summary fast";
            if (sA.EndKind != RunEndKind.Win) return "fast crossing should win, end=" + sA.EndKind + " tick=" + sA.EndTick;
            if (!fast.IsBridgeCollapsed("bridge_c")) return "bridge should have collapsed later in the same run";

            StageSimulation slow = new StageSimulation(d);
            slow.Launch(0, 0);
            RunSummary sB = slow.RunToEnd();
            if (sB == null) return "no summary slow";
            if (sB.EndKind != RunEndKind.Catch) return "slow crossing should fall when the bridge collapses, end=" + sB.EndKind + " tick=" + sB.EndTick;
            if (!slow.IsBridgeCollapsed("bridge_c")) return "bridge not marked collapsed after fall";
            if (sB.Won) return "slow crossing should not win";
            return null;
        }

        private static StageDef MoverStage(int runeCol)
        {
            string floor = "#g" + new string('i', 18) + "g" + new string('i', 2) + "#";
            List<StageObject> objs = new List<StageObject>();
            objs.Add(O("start", StageKinds.StartPad, 1, 7));
            objs.Add(O("rune_r", StageKinds.RuneSwitch, runeCol, 7));
            StageObject mv = O("block_b", StageKinds.MovingBlock, 8, 7);
            mv.StateBX = 8; mv.StateBY = 4; // rises 288 px out of the lane at 384 px/s
            mv.LinkedSwitch = "rune_r";
            objs.Add(mv);
            objs.Add(Exit("exit", 20, 7, 20, 8));
            objs.Add(O("shard_a", StageKinds.EchoShard, 2, 7));
            objs.Add(O("shard_b", StageKinds.EchoShard, 3, 7));
            objs.Add(O("shard_c", StageKinds.EchoShard, 5, 7));
            return Make(FlatRows(floor), objs, "exit", None(), Sh3());
        }

        private static string CheckMovingBlock()
        {
            StageSimulation open = new StageSimulation(MoverStage(4));
            open.Launch(0, 30);
            RunSummary sA = open.RunToEnd();
            if (sA == null) return "no summary (lane open)";
            if (sA.EndKind != RunEndKind.Win) return "rune-cleared lane should win, end=" + sA.EndKind + " tick=" + sA.EndTick;
            if (!sA.RunesLit.Contains("rune_r")) return "rune_r not lit";

            StageSimulation blocked = new StageSimulation(MoverStage(15));
            blocked.Launch(0, 30);
            RunSummary sB = blocked.RunToEnd();
            if (sB == null) return "no summary (lane blocked)";
            if (sB.EndKind != RunEndKind.Gripped) return "blocked lane: end=" + sB.EndKind + " tick=" + sB.EndTick;
            if (blocked.LastGripTileX != 1) return "blocked lane: expected bounce back to start pad, tile " + blocked.LastGripTileX;
            if (sB.Won) return "blocked lane should not win";
            return null;
        }

        private static string CheckBoostCap()
        {
            string floor = "#g" + new string('b', 21) + "#";
            List<StageObject> objs = new List<StageObject>();
            objs.Add(O("start", StageKinds.StartPad, 1, 7));
            objs.Add(Exit("exit", 1, 0, 1, 8));
            objs.Add(O("shard_a", StageKinds.EchoShard, 2, 7));
            objs.Add(O("shard_b", StageKinds.EchoShard, 3, 7));
            objs.Add(O("shard_c", StageKinds.EchoShard, 4, 7));
            StageDef d = Make(FlatRows(floor), objs, "exit", None(), Sh3());
            StageSimulation sim = new StageSimulation(d);
            sim.Launch(0, 0);
            double peak = 0.0;
            for (int k = 0; k < 60 && sim.RunActive; k++)
            {
                sim.TickRun();
                double sp = Vec2.Length(sim.NivoVel).ToDouble();
                if (sp > peak) peak = sp;
            }
            if (!sim.RunActive) return "run ended early: " + sim.LastRunEnd;
            double finalSpeed = Vec2.Length(sim.NivoVel).ToDouble();
            if (Math.Abs(finalSpeed - SimConstants.VMax) > 1.0) return "boost final speed " + finalSpeed;
            if (peak > SimConstants.VMax + 1.0) return "speed cap exceeded: " + peak;
            return null;
        }
    }
}
