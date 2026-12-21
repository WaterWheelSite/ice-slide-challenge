using System;
using System.Collections.Generic;

namespace IceSlide.Domain
{
    public enum RunEndKind { None = 0, Gripped = 1, Win = 2, Catch = 3, Timeout = 4, Stalled = 5 }
    public enum NivoMode { Gripped = 0, Running = 1, Reforming = 2 }
    public enum SurfaceMat { Ice = 0, Slow = 1, Grip = 2, BoostRight = 3, BoostLeft = 4 }

    public class RecordedTrajectory
    {
        public string SlabUid;
        public List<Vec2> Positions = new List<Vec2>();
        public RunEndKind EndKind;
        public bool Valid;

        public RecordedTrajectory Clone()
        {
            RecordedTrajectory r = new RecordedTrajectory();
            r.SlabUid = SlabUid;
            r.Positions = new List<Vec2>(Positions);
            r.EndKind = EndKind;
            r.Valid = Valid;
            return r;
        }
    }

    public class RunSummary
    {
        public RunEndKind EndKind;
        public int EndTick;
        public bool Won;
        public bool StageComplete;
        public bool ExitSealsMet;
        public bool SealedNudge;
        public int ChainEvents;
        public List<string> RunesLit = new List<string>();
        public List<string> ShardsCollected = new List<string>();
        public List<string> BarriersBroken = new List<string>();
        public List<string> PlatesHeld = new List<string>();
        public List<string> EchoesStarted = new List<string>();
        public List<string> RecordingsStored = new List<string>();
    }

    public class EchoView
    {
        public string Uid;
        public string Kind;
        public Vec2 Pos;
        public bool Visible;
        public bool IsGhost;
    }

    /// <summary>
    /// Deterministic sliding / device / echo simulation (GAME-SLIDE-01 + GAME-DEVICE-01 + GAME-ECHO-01).
    /// Pure C#, no UnityEngine, no floating point, no RNG. Shared by Unity runtime and the headless harness.
    /// </summary>
    public class StageSimulation
    {
        private readonly StageDef def;
        private readonly ObjectCategory[] cat;
        private readonly int objCount;
        private readonly int exitIndex;
        private readonly int[] sealIndices;
        private readonly int startIndex;

        // persistent within a stage attempt
        private readonly bool[] runeOn;
        private readonly bool[] shardTaken;
        private readonly bool[] barrierBroken;
        private readonly bool[] bridgeCollapsed;
        private readonly bool[] deviceState;
        private readonly RecordedTrajectory[] recording;
        private readonly bool[] armed;

        // per-run
        private readonly bool[] plateHeld;
        private readonly bool[] bridgeEchoSolid;
        private readonly bool[] doorOpen;
        private readonly bool[] fountainStarted;
        private readonly int[] fountainStartTick;
        private readonly bool[] slabCrossed;
        private readonly int[] collapseStart;
        private readonly Fix[] devPct; // persistent 0..1 position/angle fraction for switch-linked movers and rotators
        private Fix prevRotS;          // parameter along a rotator beam where Nivo is carried

        private Vec2 nivoPos;
        private Vec2 nivoVel;
        private NivoMode mode;
        private bool runActive;
        private int runTick;
        private bool stageComplete;
        private Vec2 lastGripPos;
        private int lastGripTileX;
        private int lastGripTileY;
        private RunEndKind lastRunEnd;
        private int lastEndTick = -1;
        private RunSummary lastSummary;
        private int armedCount;

        private readonly List<Vec2> trajectory = new List<Vec2>();
        private readonly List<EchoRuntime> echoes = new List<EchoRuntime>();
        private readonly List<Snapshot> undoStack = new List<Snapshot>();

        private readonly List<string> runRunesLit = new List<string>();
        private readonly List<string> runShards = new List<string>();
        private readonly List<string> runBarriers = new List<string>();
        private readonly List<string> runEchoesStarted = new List<string>();
        private readonly List<string> runRecordings = new List<string>();
        private int runChain;
        private bool sealedNudgeThisRun;

        // per-substep scratch
        private bool prevGrounded;
        private SurfaceMat prevMat;
        private int prevObj;
        private bool tickCaught;
        private bool tickGripped;
        private bool tickStalled;
        private readonly Fix dtSub = new Fix(546); // 1/120 s in Q16.16 (65536/120 truncated)
        private readonly Fix rFix = Fix.FromInt(SimConstants.Radius);

        private class EchoRuntime
        {
            public int ObjIndex;
            public bool IsGhost;
            public RecordedTrajectory Rec;
            public EchoTimeline Timeline;
            public int StartTick;
            public Vec2 Pos;
            public bool Visible;
        }

        private class Snapshot
        {
            public bool[] RuneOn, ShardTaken, BarrierBroken, BridgeCollapsed, DeviceState, Armed;
            public RecordedTrajectory[] Recording;
            public Fix[] DevPct;
            public Vec2 LastGripPos;
            public int LastGripTileX, LastGripTileY;
            public Vec2 NivoPos;
            public bool StageComplete;
            public int ArmedCount;
        }

        public StageSimulation(StageDef stageDef)
        {
            if (stageDef == null) throw new ArgumentNullException("stageDef");
            def = stageDef;
            objCount = def.Objects.Count;
            cat = new ObjectCategory[objCount];
            for (int i = 0; i < objCount; i++) cat[i] = StageKinds.CategoryOf(def.Objects[i].Kind);
            exitIndex = def.ObjectIndex(def.ExitUid);
            sealIndices = new int[def.ExitSealIds.Count];
            for (int i = 0; i < sealIndices.Length; i++) sealIndices[i] = def.ObjectIndex(def.ExitSealIds[i]);
            startIndex = FindStart();
            runeOn = new bool[objCount];
            shardTaken = new bool[objCount];
            barrierBroken = new bool[objCount];
            bridgeCollapsed = new bool[objCount];
            deviceState = new bool[objCount];
            recording = new RecordedTrajectory[objCount];
            armed = new bool[objCount];
            plateHeld = new bool[objCount];
            bridgeEchoSolid = new bool[objCount];
            doorOpen = new bool[objCount];
            fountainStarted = new bool[objCount];
            fountainStartTick = new int[objCount];
            slabCrossed = new bool[objCount];
            collapseStart = new int[objCount];
            devPct = new Fix[objCount];
            Reset();
        }

        private int FindStart()
        {
            for (int i = 0; i < objCount; i++) if (cat[i] == ObjectCategory.StartPad) return i;
            return -1;
        }

        // ------------------------------------------------------------------ public state

        public StageDef Def { get { return def; } }
        public Vec2 NivoPos { get { return nivoPos; } }
        public Vec2 NivoVel { get { return nivoVel; } }
        public NivoMode Mode { get { return mode; } }
        public bool RunActive { get { return runActive; } }
        public int RunTick { get { return runTick; } }
        public bool StageComplete { get { return stageComplete; } }
        public RunEndKind LastRunEnd { get { return lastRunEnd; } }
        public int LastEndTick { get { return lastEndTick; } }
        public RunSummary LastSummary { get { return lastSummary; } }
        public Vec2 LastGripPos { get { return lastGripPos; } }
        public int LastGripTileX { get { return lastGripTileX; } }
        public int LastGripTileY { get { return lastGripTileY; } }
        public int ArmedCount { get { return armedCount; } }
        public bool CanUndo { get { return !runActive && undoStack.Count > 0; } }
        public IList<Vec2> Trajectory { get { return trajectory; } }

        public bool IsRuneOn(string uid) { int i = def.ObjectIndex(uid); return i >= 0 && runeOn[i]; }
        public bool IsShardTaken(string uid) { int i = def.ObjectIndex(uid); return i >= 0 && shardTaken[i]; }
        public bool IsArmed(string uid) { int i = def.ObjectIndex(uid); return i >= 0 && armed[i]; }
        public bool HasRecording(string uid) { int i = def.ObjectIndex(uid); return i >= 0 && recording[i] != null && recording[i].Valid; }
        public bool IsBarrierBroken(string uid) { int i = def.ObjectIndex(uid); return i >= 0 && barrierBroken[i]; }
        public bool IsBridgeCollapsed(string uid) { int i = def.ObjectIndex(uid); return i >= 0 && bridgeCollapsed[i]; }

        public List<EchoView> GetEchoViews()
        {
            List<EchoView> list = new List<EchoView>();
            for (int k = 0; k < echoes.Count; k++)
            {
                EchoRuntime e = echoes[k];
                EchoView v = new EchoView();
                v.Uid = def.Objects[e.ObjIndex].Uid;
                v.Kind = def.Objects[e.ObjIndex].Kind;
                v.Pos = e.Pos;
                v.Visible = e.Visible;
                v.IsGhost = e.IsGhost;
                list.Add(v);
            }
            return list;
        }

        // ------------------------------------------------------------------ plan-mode actions

        public void Reset()
        {
            for (int i = 0; i < objCount; i++)
            {
                runeOn[i] = false; shardTaken[i] = false; barrierBroken[i] = false; bridgeCollapsed[i] = false;
                deviceState[i] = false; recording[i] = null; armed[i] = false;
                plateHeld[i] = false; bridgeEchoSolid[i] = false; doorOpen[i] = false;
                fountainStarted[i] = false; fountainStartTick[i] = -1; slabCrossed[i] = false; collapseStart[i] = -1;
                devPct[i] = Fix.Zero;
            }
            armedCount = 0;
            stageComplete = false;
            runActive = false;
            runTick = 0;
            lastRunEnd = RunEndKind.None;
            lastEndTick = -1;
            lastSummary = null;
            echoes.Clear();
            undoStack.Clear();
            trajectory.Clear();
            if (startIndex >= 0)
            {
                StageObject o = def.Objects[startIndex];
                lastGripTileX = o.X;
                lastGripTileY = o.Y + 1;
                lastGripPos = new Vec2(Fix.FromInt(lastGripTileX * SimConstants.Tile + SimConstants.Tile / 2),
                                       Fix.FromInt(lastGripTileY * SimConstants.Tile - SimConstants.Radius));
            }
            else
            {
                lastGripPos = Vec2.Zero; lastGripTileX = 0; lastGripTileY = 0;
            }
            nivoPos = lastGripPos;
            nivoVel = Vec2.Zero;
            mode = NivoMode.Gripped;
            prevGrounded = false; prevMat = SurfaceMat.Ice; prevObj = -1;
            tickCaught = false; tickGripped = false; tickStalled = false;
        }

        public bool ToggleArm(string uid)
        {
            if (runActive) return false;
            int i = def.ObjectIndex(uid);
            if (i < 0) return false;
            ObjectCategory c = cat[i];
            if (!StageKinds.IsEchoSource(c)) return false;
            if (armed[i]) { PushSnapshot(); armed[i] = false; armedCount--; return true; }
            if (armedCount >= SimConstants.EchoCapacity) return false;
            if (c == ObjectCategory.MemorySlab)
            {
                if (recording[i] == null || !recording[i].Valid) return false;
            }
            else
            {
                StageObject o = def.Objects[i];
                if (o.Trigger != null && o.Trigger.StartsWith("switch:")) return false;
                if (def.TimelineById(o.TimelineId) == null) return false;
            }
            PushSnapshot();
            armed[i] = true; armedCount++;
            return true;
        }

        public bool ToggleDevice(string uid)
        {
            if (runActive) return false;
            int i = def.ObjectIndex(uid);
            if (i < 0) return false;
            if (!def.Objects[i].PlayerToggle) return false;
            PushSnapshot();
            deviceState[i] = !deviceState[i];
            return true;
        }

        public bool Undo()
        {
            if (runActive || undoStack.Count == 0) return false;
            Snapshot s = undoStack[undoStack.Count - 1];
            undoStack.RemoveAt(undoStack.Count - 1);
            for (int i = 0; i < objCount; i++)
            {
                runeOn[i] = s.RuneOn[i]; shardTaken[i] = s.ShardTaken[i]; barrierBroken[i] = s.BarrierBroken[i];
                bridgeCollapsed[i] = s.BridgeCollapsed[i]; deviceState[i] = s.DeviceState[i]; armed[i] = s.Armed[i];
                recording[i] = s.Recording[i] == null ? null : s.Recording[i].Clone();
                plateHeld[i] = false; bridgeEchoSolid[i] = false; doorOpen[i] = false;
                fountainStarted[i] = false; fountainStartTick[i] = -1; slabCrossed[i] = false; collapseStart[i] = -1;
                devPct[i] = s.DevPct[i];
            }
            lastGripPos = s.LastGripPos; lastGripTileX = s.LastGripTileX; lastGripTileY = s.LastGripTileY;
            nivoPos = s.NivoPos; nivoVel = Vec2.Zero; mode = NivoMode.Gripped;
            stageComplete = s.StageComplete; armedCount = s.ArmedCount;
            echoes.Clear(); trajectory.Clear();
            prevGrounded = false; prevMat = SurfaceMat.Ice; prevObj = -1;
            return true;
        }

        private void PushSnapshot()
        {
            Snapshot s = new Snapshot();
            s.RuneOn = (bool[])runeOn.Clone(); s.ShardTaken = (bool[])shardTaken.Clone();
            s.BarrierBroken = (bool[])barrierBroken.Clone(); s.BridgeCollapsed = (bool[])bridgeCollapsed.Clone();
            s.DeviceState = (bool[])deviceState.Clone(); s.Armed = (bool[])armed.Clone();
            s.Recording = new RecordedTrajectory[objCount];
            for (int i = 0; i < objCount; i++) s.Recording[i] = recording[i] == null ? null : recording[i].Clone();
            s.DevPct = (Fix[])devPct.Clone();
            s.LastGripPos = lastGripPos; s.LastGripTileX = lastGripTileX; s.LastGripTileY = lastGripTileY;
            s.NivoPos = nivoPos; s.StageComplete = stageComplete; s.ArmedCount = armedCount;
            if (undoStack.Count >= 30) undoStack.RemoveAt(0);
            undoStack.Add(s);
        }

        public static void Direction(int elevationDeg, out Fix dx, out Fix dy)
        {
            int e = elevationDeg;
            if (e < 0) e = 0;
            if (e > 180) e = 180;
            int c, s;
            if (e <= 90)
            {
                c = MathTables.CosDegRaw(e);
                s = MathTables.SinDegRaw(e);
            }
            else
            {
                int e2 = 180 - e;
                c = -MathTables.CosDegRaw(e2);
                s = MathTables.SinDegRaw(e2);
            }
            dx = new Fix(c);
            dy = new Fix(-s);
        }

        public bool Launch(int elevationDeg, int powerPct)
        {
            if (runActive || mode != NivoMode.Gripped) return false;
            if (elevationDeg < 0) elevationDeg = 0;
            if (elevationDeg > 180) elevationDeg = 180;
            if (powerPct < 0) powerPct = 0;
            if (powerPct > 100) powerPct = 100;
            PushSnapshot();

            for (int i = 0; i < objCount; i++)
            {
                plateHeld[i] = false; bridgeEchoSolid[i] = false; doorOpen[i] = false;
                fountainStarted[i] = false; fountainStartTick[i] = -1; slabCrossed[i] = false; collapseStart[i] = -1;
            }
            runRunesLit.Clear(); runShards.Clear(); runBarriers.Clear(); runEchoesStarted.Clear(); runRecordings.Clear();
            runChain = 0; sealedNudgeThisRun = false;
            echoes.Clear();

            for (int i = 0; i < objCount; i++)
            {
                if (!armed[i]) continue;
                EchoRuntime e = new EchoRuntime();
                e.ObjIndex = i;
                if (cat[i] == ObjectCategory.MemorySlab)
                {
                    if (recording[i] == null || !recording[i].Valid) continue;
                    e.IsGhost = true; e.Rec = recording[i]; e.StartTick = 0;
                    echoes.Add(e); runEchoesStarted.Add(def.Objects[i].Uid);
                }
                else if (StageKinds.IsFountain(cat[i]))
                {
                    StageObject o = def.Objects[i];
                    if (o.Trigger != null && o.Trigger.StartsWith("switch:")) continue;
                    EchoTimeline tl = def.TimelineById(o.TimelineId);
                    if (tl == null) continue;
                    e.IsGhost = false; e.Timeline = tl; e.StartTick = 0;
                    echoes.Add(e); runEchoesStarted.Add(o.Uid);
                }
            }

            trajectory.Clear();
            trajectory.Add(nivoPos);
            int speed = SimConstants.LaunchMin + ((SimConstants.LaunchMax - SimConstants.LaunchMin) * powerPct) / 100;
            Fix dx, dy;
            Direction(elevationDeg, out dx, out dy);
            nivoVel = new Vec2(dx * Fix.FromInt(speed), dy * Fix.FromInt(speed));
            mode = NivoMode.Running;
            runActive = true;
            runTick = 0;
            prevGrounded = false; prevMat = SurfaceMat.Ice; prevObj = -1;
            tickCaught = false; tickGripped = false; tickStalled = false;
            return true;
        }

        // ------------------------------------------------------------------ run loop

        public RunSummary RunToEnd()
        {
            int guard = 0;
            while (runActive && guard <= SimConstants.MaxRunTicks + 2)
            {
                TickRun();
                guard++;
            }
            return lastSummary;
        }

        /// <summary>Advances one 60 Hz logic tick. Returns true while the run is still active.</summary>
        public bool TickRun()
        {
            if (!runActive) return false;
            int t = runTick;
            tickCaught = false;
            tickGripped = false;
            tickStalled = false;
            UpdateEchoPositions(t);
            EvaluateEchoZones(t);

            for (int sub = 0; sub < SimConstants.SubSteps; sub++)
            {
                StepSub(t);
                if (tickCaught || tickGripped) break;
            }

            trajectory.Add(nivoPos);
            EvaluateTriggers(t);

            RunEndKind end = RunEndKind.None;
            bool atExit = exitIndex >= 0 && NivoInRect(exitIndex, SimConstants.Radius);
            bool seals = ExitSealsMet();
            if (atExit && seals) end = RunEndKind.Win;
            else if (tickCaught) end = RunEndKind.Catch;
            else if (tickGripped) end = RunEndKind.Gripped;
            else if (tickStalled) end = RunEndKind.Stalled;
            else if (t + 1 >= SimConstants.MaxRunTicks) end = RunEndKind.Timeout;
            else if (atExit && !seals) sealedNudgeThisRun = true;

            if (end != RunEndKind.None)
            {
                FinalizeRun(end, t);
                return false;
            }
            runTick = t + 1;
            return true;
        }

        private void FinalizeRun(RunEndKind endKind, int t)
        {
            lastRunEnd = endKind;
            lastEndTick = t;
            bool sealsMet = ExitSealsMet();

            runRecordings.Clear();
            if (trajectory.Count == 0) trajectory.Add(nivoPos);
            for (int i = 0; i < objCount; i++)
            {
                if (cat[i] != ObjectCategory.MemorySlab || !slabCrossed[i]) continue;
                RecordedTrajectory rec = new RecordedTrajectory();
                rec.SlabUid = def.Objects[i].Uid;
                rec.Positions = new List<Vec2>(trajectory);
                rec.EndKind = endKind;
                rec.Valid = true;
                recording[i] = rec;
                runRecordings.Add(def.Objects[i].Uid);
            }

            RunSummary s = new RunSummary();
            s.EndKind = endKind;
            s.EndTick = t;
            s.Won = endKind == RunEndKind.Win;
            s.StageComplete = endKind == RunEndKind.Win;
            s.ExitSealsMet = sealsMet;
            s.SealedNudge = sealedNudgeThisRun;
            s.ChainEvents = runChain;
            s.RunesLit.AddRange(runRunesLit);
            s.ShardsCollected.AddRange(runShards);
            s.BarriersBroken.AddRange(runBarriers);
            s.EchoesStarted.AddRange(runEchoesStarted);
            s.RecordingsStored.AddRange(runRecordings);
            for (int i = 0; i < objCount; i++) if (cat[i] == ObjectCategory.PressurePlate && plateHeld[i]) s.PlatesHeld.Add(def.Objects[i].Uid);
            lastSummary = s;

            if (endKind == RunEndKind.Win)
            {
                stageComplete = true;
                nivoVel = Vec2.Zero;
                mode = NivoMode.Gripped;
            }
            else if (endKind == RunEndKind.Gripped)
            {
                nivoVel = Vec2.Zero;
                mode = NivoMode.Gripped;
            }
            else
            {
                // Catch / Stalled / Timeout: safe-return to the last grip spot (no fail, nothing lost)
                nivoVel = Vec2.Zero;
                nivoPos = lastGripPos;
                mode = NivoMode.Gripped;
            }

            for (int i = 0; i < objCount; i++)
            {
                if (cat[i] == ObjectCategory.CollapsingBridge && collapseStart[i] >= 0) bridgeCollapsed[i] = true;
                armed[i] = false;
                collapseStart[i] = -1;
            }
            armedCount = 0;
            echoes.Clear();
            runActive = false;
            prevGrounded = false; prevObj = -1;
        }

        // ------------------------------------------------------------------ physics

        private void StepSub(int t)
        {
            if (tickCaught || tickGripped) return;

            // 0. advance switch-linked movers/rotators and carry Nivo if he is standing on one
            AdvanceLinkedDevicesAndCarry();

            // 1. surface forces from the contact found in the previous substep
            if (prevGrounded && prevObj < 0)
            {
                if (prevMat == SurfaceMat.Slow)
                {
                    Fix speed = Vec2.Length(nivoVel);
                    Fix restSpeed = Fix.FromInt(SimConstants.RestSpeed);
                    if (speed <= restSpeed)
                    {
                        nivoVel = Vec2.Zero;
                        tickStalled = true;
                    }
                    else
                    {
                        Fix dec = Fix.FromInt(SimConstants.SlowDecel) * dtSub;
                        if (dec >= speed) { nivoVel = Vec2.Zero; tickStalled = true; }
                        else { Fix f = (speed - dec) / speed; nivoVel = nivoVel * f; }
                    }
                }
                else if (prevMat == SurfaceMat.BoostRight || prevMat == SurfaceMat.BoostLeft)
                {
                    Fix speed = Vec2.Length(nivoVel);
                    Fix acc = Fix.FromInt(SimConstants.BoostAccel) * dtSub;
                    Vec2 dir;
                    if (speed >= Fix.FromInt(SimConstants.BoostMinSpeed)) dir = new Vec2(nivoVel.X / speed, nivoVel.Y / speed);
                    else dir = new Vec2(prevMat == SurfaceMat.BoostRight ? Fix.One : -Fix.One, Fix.Zero);
                    nivoVel = nivoVel + dir * acc;
                }
            }

            // 2. gravity
            nivoVel = new Vec2(nivoVel.X, nivoVel.Y + Fix.FromInt(SimConstants.Gravity) * dtSub);

            // 3. integrate
            nivoPos = new Vec2(nivoPos.X + nivoVel.X * dtSub, nivoPos.Y + nivoVel.Y * dtSub);

            // 4. collisions
            bool grounded = false;
            SurfaceMat gmat = SurfaceMat.Ice;
            int gobj = -1;
            int gtx = -1, gty = -1;
            Fix groundRotS = Fix.Zero;
            CollideTerrain(ref grounded, ref gmat, ref gobj, ref gtx, ref gty);
            if (!tickCaught) CollideDevices(ref grounded, ref gmat, ref gobj, ref gtx, ref gty, ref groundRotS);

            if (!tickCaught)
            {
                if (nivoPos.Y > Fix.FromInt(SimConstants.WorldCatchY) || nivoPos.X < Fix.Zero || nivoPos.X > Fix.FromInt(def.Cols * SimConstants.Tile))
                    tickCaught = true;
            }

            ClampSpeed();

            // 5. grip stop (center over the grip tile, after launch grace)
            if (!tickCaught && grounded && gobj < 0 && gmat == SurfaceMat.Grip)
            {
                int px = nivoPos.X.Raw >> Fix.Shift;
                int tileCol = px >= 0 ? px / SimConstants.Tile : -1;
                if (tileCol == gtx && t >= SimConstants.LaunchGraceTicks)
                {
                    nivoVel = Vec2.Zero;
                    tickGripped = true;
                    lastGripPos = nivoPos;
                    lastGripTileX = gtx;
                    lastGripTileY = gty;
                }
            }

            if (grounded && gobj >= 0 && cat[gobj] == ObjectCategory.RotatingPlatform) prevRotS = groundRotS;
            prevGrounded = grounded && !tickGripped && !tickCaught;
            prevMat = gmat;
            prevObj = gobj;
        }

        private void ClampSpeed()
        {
            long sq = Vec2.DotLong(nivoVel, nivoVel);
            long maxSq = ((long)SimConstants.VMax * SimConstants.VMax) << Fix.Shift;
            if (sq > maxSq)
            {
                Fix speed = Fix.SqrtLongQ16(sq);
                Fix f = Fix.FromInt(SimConstants.VMax) / speed;
                nivoVel = nivoVel * f;
            }
        }

        private void CollideTerrain(ref bool grounded, ref SurfaceMat gmat, ref int gobj, ref int gtx, ref int gty)
        {
            int px = nivoPos.X.Raw >> Fix.Shift;
            int py = nivoPos.Y.Raw >> Fix.Shift;
            int ccx = FloorDiv(px, SimConstants.Tile);
            int ccy = FloorDiv(py, SimConstants.Tile);
            int centreCol = px >= 0 ? px / SimConstants.Tile : -1;

            for (int dy = -1; dy <= 1 && !tickCaught; dy++)
            {
                for (int dx = -1; dx <= 1 && !tickCaught; dx++)
                {
                    int tx = ccx + dx, ty = ccy + dy;
                    if (tx < 0 || ty < 0 || tx >= def.Cols || ty >= def.Rows) continue;
                    TerrainKind k = def.TerrainAt(tx, ty);
                    if (k == TerrainKind.Air) continue;
                    Fix x0 = Fix.FromInt(tx * SimConstants.Tile);
                    Fix y0 = Fix.FromInt(ty * SimConstants.Tile);
                    Fix x1 = Fix.FromInt((tx + 1) * SimConstants.Tile);
                    Fix y1 = Fix.FromInt((ty + 1) * SimConstants.Tile);
                    Vec2 n; Fix pen;
                    bool hit = false;
                    switch (k)
                    {
                        case TerrainKind.Rock:
                            hit = CircleRect(nivoPos, x0, y0, x1, y1, rFix, out n, out pen);
                            if (hit) { nivoPos = nivoPos + n * pen; tickCaught = true; }
                            break;
                        case TerrainKind.IceFloor:
                        case TerrainKind.SlowFloor:
                        case TerrainKind.GripFloor:
                        case TerrainKind.BoostRight:
                        case TerrainKind.BoostLeft:
                        case TerrainKind.IceBlock:
                            hit = CircleRect(nivoPos, x0, y0, x1, y1, rFix, out n, out pen);
                            if (hit)
                            {
                                nivoPos = nivoPos + n * pen;
                                if (n.Y <= -Fix.SqrtHalf)
                                {
                                    FloorResponse(n, MaterialOf(k), -1, tx, ty, centreCol == tx, ref grounded, ref gmat, ref gobj, ref gtx, ref gty);
                                }
                                else
                                {
                                    ElasticResponse(n);
                                }
                            }
                            break;
                        case TerrainKind.SlopeUp:
                            hit = CircleTriangle(nivoPos, new Vec2(x0, y1), new Vec2(x1, y1), new Vec2(x1, y0), rFix, out n, out pen);
                            if (hit)
                            {
                                nivoPos = nivoPos + n * pen;
                                if (n.Y <= -Fix.SqrtHalf) FloorResponse(n, SurfaceMat.Ice, -1, tx, ty, centreCol == tx, ref grounded, ref gmat, ref gobj, ref gtx, ref gty);
                                else ElasticResponse(n);
                            }
                            break;
                        case TerrainKind.SlopeDown:
                            hit = CircleTriangle(nivoPos, new Vec2(x0, y0), new Vec2(x0, y1), new Vec2(x1, y1), rFix, out n, out pen);
                            if (hit)
                            {
                                nivoPos = nivoPos + n * pen;
                                if (n.Y <= -Fix.SqrtHalf) FloorResponse(n, SurfaceMat.Ice, -1, tx, ty, centreCol == tx, ref grounded, ref gmat, ref gobj, ref gtx, ref gty);
                                else ElasticResponse(n);
                            }
                            break;
                        case TerrainKind.CurveNE:
                        case TerrainKind.CurveNW:
                        case TerrainKind.CurveSE:
                        case TerrainKind.CurveSW:
                            hit = CircleQuarter(nivoPos, k, x0, y0, x1, y1, rFix, out n, out pen);
                            if (hit)
                            {
                                nivoPos = nivoPos + n * pen;
                                ElasticResponse(n); // curved ice arcs are elastic (e = 1.0)
                            }
                            break;
                    }
                }
            }
        }

        private static SurfaceMat MaterialOf(TerrainKind k)
        {
            switch (k)
            {
                case TerrainKind.SlowFloor: return SurfaceMat.Slow;
                case TerrainKind.GripFloor: return SurfaceMat.Grip;
                case TerrainKind.BoostRight: return SurfaceMat.BoostRight;
                case TerrainKind.BoostLeft: return SurfaceMat.BoostLeft;
                default: return SurfaceMat.Ice;
            }
        }

        private void FloorResponse(Vec2 n, SurfaceMat mat, int objIndex, int tileX, int tileY, bool centreOverThisTile,
            ref bool grounded, ref SurfaceMat gmat, ref int gobj, ref int gtx, ref int gty)
        {
            Fix vn = Vec2.Dot(nivoVel, n);
            if (vn < Fix.Zero) nivoVel = nivoVel - n * vn; // project onto the tangent (no bounce)
            if (!grounded || (centreOverThisTile && gobj < 0 && objIndex < 0))
            {
                grounded = true; gmat = mat; gobj = objIndex; gtx = tileX; gty = tileY;
            }
        }

        private void ElasticResponse(Vec2 n)
        {
            Fix vn = Vec2.Dot(nivoVel, n);
            if (vn < Fix.Zero) nivoVel = nivoVel - n * (vn * Fix.FromInt(2));
        }

        private void CollideDevices(ref bool grounded, ref SurfaceMat gmat, ref int gobj, ref int gtx, ref int gty, ref Fix rotS)
        {
            for (int i = 0; i < objCount && !tickCaught; i++)
            {
                ObjectCategory c = cat[i];
                if (c == ObjectCategory.MovingBlock)
                {
                    CollideMover(i, ref grounded, ref gmat, ref gobj);
                }
                else if (c == ObjectCategory.RotatingPlatform)
                {
                    CollideRotator(i, DevicePct(i), ref grounded, ref gmat, ref gobj, ref rotS);
                }
                else if (c == ObjectCategory.EchoBridge)
                {
                    if (bridgeEchoSolid[i]) CollidePlatform(i, ref grounded, ref gmat, ref gobj);
                }
                else if (c == ObjectCategory.CollapsingBridge)
                {
                    if (!bridgeCollapsed[i]) CollidePlatform(i, ref grounded, ref gmat, ref gobj);
                }
                else if (c == ObjectCategory.EchoDoor)
                {
                    if (!AllSocketsActive(i)) CollideElasticBox(i);
                }
                else if (c == ObjectCategory.FrozenWaterfall)
                {
                    if (IsWaterfallFrozen(i)) CollideElasticBox(i);
                }
                else if (c == ObjectCategory.IceBarrier)
                {
                    if (!barrierBroken[i]) CollideBarrier(i);
                }
            }
        }

        private void ObjectBox(int i, out Fix x0, out Fix y0, out Fix x1, out Fix y1)
        {
            StageObject o = def.Objects[i];
            int minCx = o.X, maxCx = o.X, minCy = o.Y, maxCy = o.Y;
            if (o.Cells != null && o.Cells.Count > 0)
            {
                minCx = o.Cells[0].X; maxCx = o.Cells[0].X; minCy = o.Cells[0].Y; maxCy = o.Cells[0].Y;
                for (int k = 1; k < o.Cells.Count; k++)
                {
                    Cell cell = o.Cells[k];
                    if (cell.X < minCx) minCx = cell.X;
                    if (cell.X > maxCx) maxCx = cell.X;
                    if (cell.Y < minCy) minCy = cell.Y;
                    if (cell.Y > maxCy) maxCy = cell.Y;
                }
            }
            x0 = Fix.FromInt(minCx * SimConstants.Tile);
            y0 = Fix.FromInt(minCy * SimConstants.Tile);
            x1 = Fix.FromInt((maxCx + 1) * SimConstants.Tile);
            y1 = Fix.FromInt((maxCy + 1) * SimConstants.Tile);
        }

        private void CollidePlatform(int i, ref bool grounded, ref SurfaceMat gmat, ref int gobj)
        {
            Fix x0, y0, x1, y1;
            ObjectBox(i, out x0, out y0, out x1, out y1);
            Vec2 n; Fix pen;
            if (!CircleRect(nivoPos, x0, y0, x1, y0 + Fix.FromInt(16), rFix, out n, out pen)) return;
            nivoPos = nivoPos + n * pen;
            if (n.Y <= -Fix.SqrtHalf) FloorResponse(n, SurfaceMat.Ice, i, -1, -1, false, ref grounded, ref gmat, ref gobj, ref gtxDummy, ref gtyDummy);
            else ElasticResponse(n);
        }

        private int gtxDummy = -1;
        private int gtyDummy = -1;

        private void CollideElasticBox(int i)
        {
            Fix x0, y0, x1, y1;
            ObjectBox(i, out x0, out y0, out x1, out y1);
            Vec2 n; Fix pen;
            if (!CircleRect(nivoPos, x0, y0, x1, y1, rFix, out n, out pen)) return;
            nivoPos = nivoPos + n * pen;
            ElasticResponse(n);
        }

        private void CollideBarrier(int i)
        {
            Fix x0, y0, x1, y1;
            ObjectBox(i, out x0, out y0, out x1, out y1);
            Vec2 n; Fix pen;
            if (!CircleRect(nivoPos, x0, y0, x1, y1, rFix, out n, out pen)) return;
            nivoPos = nivoPos + n * pen;
            Fix vn = Vec2.Dot(nivoVel, n);
            if (vn >= Fix.Zero) return;
            Fix speed = -vn;
            if (speed >= Fix.FromInt(SimConstants.BarrierBreakSpeed))
            {
                barrierBroken[i] = true;
                runBarriers.Add(def.Objects[i].Uid);
                runChain++;
                nivoVel = nivoVel * Fix.FromDouble(SimConstants.BarrierSpeedPct / 100.0);
            }
            else
            {
                ElasticResponse(n);
            }
        }

        // ------------------------------------------------------------------ triggers and echo

        private void UpdateEchoPositions(int t)
        {
            for (int k = 0; k < echoes.Count; k++)
            {
                EchoRuntime e = echoes[k];
                if (e.IsGhost)
                {
                    RecordedTrajectory rec = e.Rec;
                    if (rec == null || rec.Positions.Count == 0) { e.Visible = false; continue; }
                    int idx = t - e.StartTick;
                    if (idx < 0) idx = 0;
                    if (idx < rec.Positions.Count) { e.Pos = rec.Positions[idx]; e.Visible = true; }
                    else if (rec.EndKind == RunEndKind.Gripped) { e.Pos = rec.Positions[rec.Positions.Count - 1]; e.Visible = true; }
                    else e.Visible = false;
                }
                else
                {
                    EchoTimeline tl = e.Timeline;
                    if (tl == null) { e.Visible = false; continue; }
                    int lt = t - e.StartTick;
                    if (lt < tl.TickStart) { e.Visible = false; continue; }
                    if (lt >= tl.TickEnd)
                    {
                        if (tl.HoldAtEnd) { e.Pos = new Vec2(Fix.FromInt(tl.ToX), Fix.FromInt(tl.ToY)); e.Visible = true; }
                        else e.Visible = false;
                    }
                    else
                    {
                        int dur = tl.TickEnd - tl.TickStart;
                        int num = lt - tl.TickStart;
                        Fix ratio = Fix.FromInt(num) / Fix.FromInt(dur);
                        Fix fx = Fix.FromInt(tl.FromX) + Fix.FromInt(tl.ToX - tl.FromX) * ratio;
                        Fix fy = Fix.FromInt(tl.FromY) + Fix.FromInt(tl.ToY - tl.FromY) * ratio;
                        e.Pos = new Vec2(fx, fy);
                        e.Visible = true;
                    }
                }
            }
        }

        private void EvaluateEchoZones(int t)
        {
            for (int k = 0; k < echoes.Count; k++)
            {
                EchoRuntime e = echoes[k];
                if (e.IsGhost || e.Timeline == null || e.Timeline.Zones.Count == 0) continue;
                EchoTimeline tl = e.Timeline;
                for (int z = 0; z < tl.Zones.Count; z++)
                {
                    EchoZone zone = tl.Zones[z];
                    if (t < zone.ActiveFrom || t > zone.ActiveTo) continue;
                    Fix x0 = Fix.FromInt(zone.MinCol * SimConstants.Tile);
                    Fix y0 = Fix.FromInt(zone.MinRow * SimConstants.Tile);
                    Fix x1 = Fix.FromInt((zone.MaxCol + 1) * SimConstants.Tile);
                    Fix y1 = Fix.FromInt((zone.MaxRow + 1) * SimConstants.Tile);
                    if (NivoInRect(x0, y0, x1, y1, SimConstants.Radius)) tickCaught = true;
                }
            }
        }

        private void EvaluateTriggers(int t)
        {
            for (int i = 0; i < objCount; i++)
            {
                ObjectCategory c = cat[i];
                if (c == ObjectCategory.Other || c == ObjectCategory.StartPad || c == ObjectCategory.ExitCrystal || c == ObjectCategory.AvalancheZone) continue;
                bool nivoIn = NivoInRect(i, SimConstants.Radius);
                bool echoIn = AnyEchoInRect(i, SimConstants.Radius);
                switch (c)
                {
                    case ObjectCategory.RuneSwitch:
                        if ((nivoIn || echoIn) && !runeOn[i])
                        {
                            runeOn[i] = true;
                            runRunesLit.Add(def.Objects[i].Uid);
                            runChain++;
                            StartSwitchTriggeredFountains(def.Objects[i].Uid, t);
                        }
                        break;
                    case ObjectCategory.PressurePlate:
                        {
                            bool held = nivoIn || echoIn;
                            if (held && !plateHeld[i]) runChain++;
                            plateHeld[i] = held;
                        }
                        break;
                    case ObjectCategory.EchoShard:
                        if (nivoIn && !shardTaken[i])
                        {
                            shardTaken[i] = true;
                            runShards.Add(def.Objects[i].Uid);
                            runChain++;
                        }
                        break;
                    case ObjectCategory.MemorySlab:
                        if (nivoIn) slabCrossed[i] = true;
                        break;
                    case ObjectCategory.EchoBridge:
                        {
                            bool solid = AnyEchoInCells(i, SimConstants.Radius);
                            if (solid && !bridgeEchoSolid[i]) runChain++;
                            bridgeEchoSolid[i] = solid;
                        }
                        break;
                    case ObjectCategory.EchoDoor:
                        {
                            bool open = AllSocketsActive(i);
                            if (open && !doorOpen[i]) runChain++;
                            doorOpen[i] = open;
                        }
                        break;
                    case ObjectCategory.CollapsingBridge:
                        if (!bridgeCollapsed[i])
                        {
                            if (collapseStart[i] < 0 && NivoTouchesPlatform(i)) collapseStart[i] = t;
                            if (collapseStart[i] >= 0 && t - collapseStart[i] >= SimConstants.CollapseTicks)
                            {
                                bridgeCollapsed[i] = true;
                                runChain++;
                            }
                        }
                        break;
                }
            }
        }

        private void StartSwitchTriggeredFountains(string runeUid, int t)
        {
            string trigger = "switch:" + runeUid;
            for (int j = 0; j < objCount; j++)
            {
                if (!StageKinds.IsFountain(cat[j])) continue;
                StageObject o = def.Objects[j];
                if (o.Trigger != trigger || fountainStarted[j]) continue;
                EchoTimeline tl = def.TimelineById(o.TimelineId);
                if (tl == null) continue;
                fountainStarted[j] = true;
                fountainStartTick[j] = t;
                EchoRuntime e = new EchoRuntime();
                e.ObjIndex = j; e.IsGhost = false; e.Timeline = tl; e.StartTick = t;
                echoes.Add(e);
                runEchoesStarted.Add(o.Uid);
            }
        }

        private bool ExitSealsMet()
        {
            for (int k = 0; k < sealIndices.Length; k++)
            {
                int i = sealIndices[k];
                if (i < 0) return false;
                if (cat[i] == ObjectCategory.RuneSwitch) { if (!runeOn[i]) return false; }
                else if (cat[i] == ObjectCategory.PressurePlate) { if (!plateHeld[i]) return false; }
                else return false;
            }
            return true;
        }

        private bool AllSocketsActive(int doorIndex)
        {
            List<string> sockets = def.Objects[doorIndex].Sockets;
            if (sockets == null || sockets.Count == 0) return false;
            for (int k = 0; k < sockets.Count; k++)
            {
                int j = def.ObjectIndex(sockets[k]);
                if (j < 0) return false;
                if (cat[j] == ObjectCategory.RuneSwitch) { if (!runeOn[j]) return false; }
                else if (cat[j] == ObjectCategory.PressurePlate) { if (!plateHeld[j]) return false; }
                else return false;
            }
            return true;
        }

        private bool IsWaterfallFrozen(int i)
        {
            string link = def.Objects[i].LinkedSwitch;
            if (string.IsNullOrEmpty(link)) return true;
            int j = def.ObjectIndex(link);
            if (j < 0) return true;
            return !runeOn[j];
        }

        private bool NivoTouchesPlatform(int i)
        {
            Fix x0, y0, x1, y1;
            ObjectBox(i, out x0, out y0, out x1, out y1);
            // +1 px tolerance: fixed-point sqrt floor can leave the resting centre a fraction above the exact radius line
            return NivoInRect(x0, y0, x1, y0 + Fix.FromInt(16), SimConstants.Radius + 1);
        }

        private void RectOfObject(int i, out Fix x0, out Fix y0, out Fix x1, out Fix y1)
        {
            StageObject o = def.Objects[i];
            if (o.Cells != null && o.Cells.Count > 0) { ObjectBox(i, out x0, out y0, out x1, out y1); return; }
            x0 = Fix.FromInt(o.X * SimConstants.Tile);
            y0 = Fix.FromInt(o.Y * SimConstants.Tile);
            x1 = Fix.FromInt((o.X + 1) * SimConstants.Tile);
            y1 = Fix.FromInt((o.Y + 1) * SimConstants.Tile);
        }

        private bool NivoInRect(int objIndex, int expand)
        {
            Fix x0, y0, x1, y1;
            RectOfObject(objIndex, out x0, out y0, out x1, out y1);
            return NivoInRect(x0, y0, x1, y1, expand);
        }

        private bool NivoInRect(Fix x0, Fix y0, Fix x1, Fix y1, int expand)
        {
            Fix e = Fix.FromInt(expand);
            return nivoPos.X >= x0 - e && nivoPos.X <= x1 + e && nivoPos.Y >= y0 - e && nivoPos.Y <= y1 + e;
        }

        private static bool PosInRect(Vec2 p, Fix x0, Fix y0, Fix x1, Fix y1, int expand)
        {
            Fix e = Fix.FromInt(expand);
            return p.X >= x0 - e && p.X <= x1 + e && p.Y >= y0 - e && p.Y <= y1 + e;
        }

        private bool AnyEchoInRect(int objIndex, int expand)
        {
            if (echoes.Count == 0) return false;
            Fix x0, y0, x1, y1;
            RectOfObject(objIndex, out x0, out y0, out x1, out y1);
            for (int k = 0; k < echoes.Count; k++)
            {
                EchoRuntime e = echoes[k];
                if (!e.Visible) continue;
                if (PosInRect(e.Pos, x0, y0, x1, y1, expand)) return true;
            }
            return false;
        }

        private bool AnyEchoInCells(int objIndex, int expand)
        {
            if (echoes.Count == 0) return false;
            StageObject o = def.Objects[objIndex];
            if (o.Cells == null || o.Cells.Count == 0)
            {
                Fix x0 = Fix.FromInt(o.X * SimConstants.Tile), y0 = Fix.FromInt(o.Y * SimConstants.Tile);
                Fix x1 = Fix.FromInt((o.X + 1) * SimConstants.Tile), y1 = Fix.FromInt((o.Y + 1) * SimConstants.Tile);
                return AnyEchoInRectXY(x0, y0, x1, y1, expand);
            }
            for (int c = 0; c < o.Cells.Count; c++)
            {
                Cell cell = o.Cells[c];
                Fix x0 = Fix.FromInt(cell.X * SimConstants.Tile), y0 = Fix.FromInt(cell.Y * SimConstants.Tile);
                Fix x1 = Fix.FromInt((cell.X + 1) * SimConstants.Tile), y1 = Fix.FromInt((cell.Y + 1) * SimConstants.Tile);
                if (AnyEchoInRectXY(x0, y0, x1, y1, expand)) return true;
            }
            return false;
        }

        private bool AnyEchoInRectXY(Fix x0, Fix y0, Fix x1, Fix y1, int expand)
        {
            for (int k = 0; k < echoes.Count; k++)
            {
                EchoRuntime e = echoes[k];
                if (!e.Visible) continue;
                if (PosInRect(e.Pos, x0, y0, x1, y1, expand)) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------ devices: movers and rotators

        private void AdvanceLinkedDevicesAndCarry()
        {
            for (int i = 0; i < objCount; i++)
            {
                ObjectCategory c = cat[i];
                if (c != ObjectCategory.MovingBlock && c != ObjectCategory.RotatingPlatform) continue;
                StageObject o = def.Objects[i];
                bool linked = !o.PlayerToggle && !string.IsNullOrEmpty(o.LinkedSwitch);
                if (!linked) continue;
                int rj = def.ObjectIndex(o.LinkedSwitch);
                Fix target = (rj >= 0 && runeOn[rj]) ? Fix.One : Fix.Zero;
                Fix oldP = devPct[i];
                Fix newP = oldP;
                if (c == ObjectCategory.MovingBlock)
                {
                    Fix ddx = Fix.FromInt((o.StateBX - o.X) * SimConstants.Tile);
                    Fix ddy = Fix.FromInt((o.StateBY - o.Y) * SimConstants.Tile);
                    long sq = Vec2.DotLong(new Vec2(ddx, ddy), new Vec2(ddx, ddy));
                    Fix dist = Fix.SqrtLongQ16(sq);
                    if (dist.Raw <= 0) { devPct[i] = target; continue; }
                    Fix step = (Fix.FromInt(SimConstants.MoverSpeed) * dtSub) / dist;
                    newP = MoveToward(oldP, target, step);
                }
                else
                {
                    Fix step = Fix.One / Fix.FromInt(SimConstants.RotatorTicks * SimConstants.SubSteps);
                    newP = MoveToward(oldP, target, step);
                }
                if (newP.Raw == oldP.Raw) continue;
                devPct[i] = newP;
                if (prevGrounded && prevObj == i)
                {
                    if (c == ObjectCategory.MovingBlock)
                    {
                        Vec2 oldAnchor, tmp; MoverAnchor(i, oldP, out oldAnchor, out tmp);
                        Vec2 newAnchor; MoverAnchor(i, newP, out newAnchor, out tmp);
                        nivoPos = nivoPos + (newAnchor - oldAnchor);
                    }
                    else
                    {
                        Vec2 a1, b1, a2, b2;
                        RotatorSegment(i, oldP, out a1, out b1);
                        RotatorSegment(i, newP, out a2, out b2);
                        Vec2 delta = (a2 - a1) + ((b2 - b1) - (a2 - a1)) * prevRotS;
                        nivoPos = nivoPos + delta;
                    }
                }
            }
        }

        private static Fix MoveToward(Fix cur, Fix target, Fix step)
        {
            if (cur < target) { Fix n = cur + step; return n > target ? target : n; }
            if (cur > target) { Fix n = cur - step; return n < target ? target : n; }
            return cur;
        }

        private Fix DevicePct(int i)
        {
            if (def.Objects[i].PlayerToggle) return deviceState[i] ? Fix.One : Fix.Zero;
            return devPct[i];
        }

        private void MoverAnchor(int i, Fix pct, out Vec2 anchor, out Vec2 unused)
        {
            StageObject o = def.Objects[i];
            Fix ax = Fix.FromInt(o.X * SimConstants.Tile), ay = Fix.FromInt(o.Y * SimConstants.Tile);
            Fix bx = Fix.FromInt(o.StateBX * SimConstants.Tile), by = Fix.FromInt(o.StateBY * SimConstants.Tile);
            anchor = new Vec2(ax + (bx - ax) * pct, ay + (by - ay) * pct);
            unused = anchor;
        }

        private void CollideMover(int i, ref bool grounded, ref SurfaceMat gmat, ref int gobj)
        {
            Vec2 a, unused;
            MoverAnchor(i, DevicePct(i), out a, out unused);
            Fix x0 = a.X, y0 = a.Y;
            Fix x1 = a.X + Fix.FromInt(SimConstants.Tile), y1 = a.Y + Fix.FromInt(SimConstants.Tile);
            Vec2 n; Fix pen;
            if (!CircleRect(nivoPos, x0, y0, x1, y1, rFix, out n, out pen)) return;
            nivoPos = nivoPos + n * pen;
            if (n.Y <= -Fix.SqrtHalf) FloorResponse(n, SurfaceMat.Ice, i, -1, -1, false, ref grounded, ref gmat, ref gobj, ref gtxDummy, ref gtyDummy);
            else ElasticResponse(n);
        }

        private static void DirDeg(int deg, out Fix dx, out Fix dy)
        {
            bool neg = deg < 0; int a = neg ? -deg : deg; if (a > 90) a = 90;
            dx = new Fix(MathTables.CosDegRaw(a));
            Fix s = new Fix(MathTables.SinDegRaw(a));
            dy = neg ? -s : s;
        }

        private void RotatorSegment(int i, Fix pct, out Vec2 a, out Vec2 b)
        {
            StageObject o = def.Objects[i];
            // Pivot = bottom-centre of the anchor cell, offset by half the beam thickness: a level beam (0 deg) is then
            // flush with floor tiles in the row below the anchor cell (top = (Y+1)*96), forming a level drawbridge.
            Fix px = Fix.FromInt(o.X * SimConstants.Tile + SimConstants.Tile / 2);
            Fix py = Fix.FromInt((o.Y + 1) * SimConstants.Tile + o.BeamThick / 2);
            Fix half = Fix.FromInt(o.BeamLen / 2);
            Fix dxa, dya, dxb, dyb;
            DirDeg(o.AngleADeg, out dxa, out dya);
            DirDeg(o.AngleBDeg, out dxb, out dyb);
            Vec2 a0 = new Vec2(px - dxa * half, py - dya * half);
            Vec2 b0 = new Vec2(px + dxa * half, py + dya * half);
            Vec2 a1 = new Vec2(px - dxb * half, py - dyb * half);
            Vec2 b1 = new Vec2(px + dxb * half, py + dyb * half);
            a = a0 + (a1 - a0) * pct;
            b = b0 + (b1 - b0) * pct;
        }

        private void CollideRotator(int i, Fix pct, ref bool grounded, ref SurfaceMat gmat, ref int gobj, ref Fix rotS)
        {
            Vec2 a, b;
            RotatorSegment(i, pct, out a, out b);
            Vec2 ab = b - a;
            long lenSqL = Vec2.DotLong(ab, ab); // Q16.16 px^2 in long: a 288 px beam exceeds the int Q16.16 range
            if (lenSqL <= 0) return;
            long dotL = Vec2.DotLong(nivoPos - a, ab);
            Fix tt = Fix.FromRaw((int)((dotL << Fix.Shift) / lenSqL));
            if (tt < Fix.Zero) tt = Fix.Zero; else if (tt > Fix.One) tt = Fix.One;
            Vec2 q = new Vec2(a.X + ab.X * tt, a.Y + ab.Y * tt);
            Fix dx = nivoPos.X - q.X; Fix dy = nivoPos.Y - q.Y;
            Fix R = rFix + Fix.FromInt(def.Objects[i].BeamThick / 2);
            long sq = SqDistLong(nivoPos, q);
            long rSq = ((long)R.Raw * R.Raw) >> Fix.Shift;
            if (sq >= rSq) return;
            Fix dist = Fix.SqrtLongQ16(sq);
            Vec2 n;
            if (dist.Raw == 0)
            {
                Vec2 dir = Vec2.Normalized(ab);
                n = new Vec2(dir.Y, -dir.X);
                if (n.Y > Fix.Zero) n = new Vec2(-n.X, -n.Y);
            }
            else n = new Vec2(dx / dist, dy / dist);
            Fix pen = R - dist;
            nivoPos = nivoPos + n * pen;
            if (n.Y <= -Fix.SqrtHalf)
            {
                FloorResponse(n, SurfaceMat.Ice, i, -1, -1, false, ref grounded, ref gmat, ref gobj, ref gtxDummy, ref gtyDummy);
                rotS = tt;
            }
            else ElasticResponse(n);
        }

        // ------------------------------------------------------------------ geometry helpers

        private static int FloorDiv(int a, int b)
        {
            int q = a / b;
            if ((a % b != 0) && ((a < 0) != (b < 0))) q--;
            return q;
        }

        private static long SqDistLong(Vec2 a, Vec2 b)
        {
            Fix dx = a.X - b.X;
            Fix dy = a.Y - b.Y;
            return (((long)dx.Raw * dx.Raw) >> Fix.Shift) + (((long)dy.Raw * dy.Raw) >> Fix.Shift);
        }

        private static Fix Cross(Vec2 a, Vec2 b)
        {
            return new Fix((int)(((long)a.X.Raw * (long)b.Y.Raw - (long)a.Y.Raw * (long)b.X.Raw) >> Fix.Shift));
        }

        private static bool CircleRect(Vec2 c, Fix x0, Fix y0, Fix x1, Fix y1, Fix r, out Vec2 n, out Fix pen)
        {
            n = Vec2.Zero; pen = Fix.Zero;
            Fix qx = c.X < x0 ? x0 : (c.X > x1 ? x1 : c.X);
            Fix qy = c.Y < y0 ? y0 : (c.Y > y1 ? y1 : c.Y);
            Fix dx = c.X - qx; Fix dy = c.Y - qy;
            if (dx.Raw == 0 && dy.Raw == 0)
            {
                Fix dl = c.X - x0; Fix dr = x1 - c.X; Fix dt = c.Y - y0; Fix db = y1 - c.Y;
                Fix m = dl; n = new Vec2(-Fix.One, Fix.Zero); pen = r + dl;
                if (dr < m) { m = dr; n = new Vec2(Fix.One, Fix.Zero); pen = r + dr; }
                if (dt < m) { m = dt; n = new Vec2(Fix.Zero, -Fix.One); pen = r + dt; }
                if (db < m) { n = new Vec2(Fix.Zero, Fix.One); pen = r + db; }
                return true;
            }
            long sq = (((long)dx.Raw * dx.Raw) >> Fix.Shift) + (((long)dy.Raw * dy.Raw) >> Fix.Shift);
            long rSq = ((long)r.Raw * r.Raw) >> Fix.Shift;
            if (sq >= rSq) return false;
            Fix dist = Fix.SqrtLongQ16(sq);
            if (dist.Raw == 0) { n = new Vec2(Fix.Zero, -Fix.One); pen = r; return true; }
            n = new Vec2(dx / dist, dy / dist);
            pen = r - dist;
            return true;
        }

        private static bool CircleTriangle(Vec2 c, Vec2 a, Vec2 b, Vec2 d, Fix r, out Vec2 n, out Fix pen)
        {
            n = Vec2.Zero; pen = Fix.Zero;
            Fix c1 = Cross(b - a, c - a);
            Fix c2 = Cross(d - b, c - b);
            Fix c3 = Cross(a - d, c - d);
            bool hasNeg = c1.Raw < 0 || c2.Raw < 0 || c3.Raw < 0;
            bool hasPos = c1.Raw > 0 || c2.Raw > 0 || c3.Raw > 0;
            bool inside = !(hasNeg && hasPos);

            Vec2 p1, p2, p3; long s1, s2, s3;
            ClosestOnSegment(c, a, b, out p1, out s1);
            ClosestOnSegment(c, b, d, out p2, out s2);
            ClosestOnSegment(c, d, a, out p3, out s3);
            Vec2 best = p1; long bestSq = s1;
            if (s2 < bestSq) { best = p2; bestSq = s2; }
            if (s3 < bestSq) { best = p3; bestSq = s3; }

            Fix dx = c.X - best.X; Fix dy = c.Y - best.Y;
            Fix dist = Fix.SqrtLongQ16(bestSq);
            long rSq = ((long)r.Raw * r.Raw) >> Fix.Shift;
            if (inside)
            {
                if (dist.Raw == 0) { n = new Vec2(-Fix.SqrtHalf, -Fix.SqrtHalf); pen = r; return true; }
                n = new Vec2(-dx / dist, -dy / dist);
                pen = r + dist;
                return true;
            }
            if (bestSq >= rSq) return false;
            if (dist.Raw == 0) { n = new Vec2(Fix.Zero, -Fix.One); pen = r; return true; }
            n = new Vec2(dx / dist, dy / dist);
            pen = r - dist;
            return true;
        }

        private static void ClosestOnSegment(Vec2 c, Vec2 a, Vec2 b, out Vec2 p, out long sq)
        {
            Vec2 ab = b - a;
            Fix lenSq = Vec2.Dot(ab, ab);
            if (lenSq.Raw <= 0) { p = a; sq = SqDistLong(c, a); return; }
            Fix t = Vec2.Dot(c - a, ab) / lenSq;
            if (t < Fix.Zero) t = Fix.Zero; else if (t > Fix.One) t = Fix.One;
            p = new Vec2(a.X + ab.X * t, a.Y + ab.Y * t);
            sq = SqDistLong(c, p);
        }

        private static bool CircleQuarter(Vec2 c, TerrainKind k, Fix x0, Fix y0, Fix x1, Fix y1, Fix r, out Vec2 n, out Fix pen)
        {
            Fix kx, ky; int sx, sy;
            if (k == TerrainKind.CurveNE) { kx = x1; ky = y0; sx = -1; sy = 1; }
            else if (k == TerrainKind.CurveNW) { kx = x0; ky = y0; sx = 1; sy = 1; }
            else if (k == TerrainKind.CurveSE) { kx = x1; ky = y1; sx = -1; sy = -1; }
            else { kx = x0; ky = y1; sx = 1; sy = -1; } // CurveSW
            Fix u = (c.X - kx) * Fix.FromInt(sx);
            Fix v = (c.Y - ky) * Fix.FromInt(sy);
            Fix R = Fix.FromInt(SimConstants.Tile);
            n = Vec2.Zero; pen = Fix.Zero;
            Fix nu = Fix.Zero, nv = Fix.Zero;
            bool hit = false;

            if (u.Raw >= 0 && v.Raw >= 0)
            {
                long sq = (((long)u.Raw * u.Raw) >> Fix.Shift) + (((long)v.Raw * v.Raw) >> Fix.Shift);
                Fix d = Fix.SqrtLongQ16(sq);
                if (d > R + r) return false;
                if (d >= R - r && d.Raw > 0)
                {
                    hit = true; nu = u / d; nv = v / d; pen = r + d - R;
                }
                else
                {
                    Fix arcExit = R - d;
                    Fix uExit = u; Fix vExit = v;
                    hit = true;
                    if (arcExit <= uExit && arcExit <= vExit && d.Raw > 0) { nu = u / d; nv = v / d; pen = r + arcExit; }
                    else if (uExit <= vExit) { nu = -Fix.One; nv = Fix.Zero; pen = r + uExit; }
                    else { nu = Fix.Zero; nv = -Fix.One; pen = r + vExit; }
                }
            }
            else if (u.Raw < 0 && v.Raw < 0)
            {
                long sq = (((long)u.Raw * u.Raw) >> Fix.Shift) + (((long)v.Raw * v.Raw) >> Fix.Shift);
                Fix d = Fix.SqrtLongQ16(sq);
                if (d >= r) return false;
                hit = true; nu = u / d; nv = v / d; pen = r - d;
            }
            else
            {
                Fix uu = u.Raw < 0 ? Fix.Zero : u;
                Fix vv = v.Raw < 0 ? Fix.Zero : v;
                long sq = (((long)uu.Raw * uu.Raw) >> Fix.Shift) + (((long)vv.Raw * vv.Raw) >> Fix.Shift);
                Fix d = Fix.SqrtLongQ16(sq);
                if (d > R)
                {
                    uu = uu * R / d;
                    vv = vv * R / d;
                }
                Fix du = u - uu; Fix dv = v - vv;
                long dsq = (((long)du.Raw * du.Raw) >> Fix.Shift) + (((long)dv.Raw * dv.Raw) >> Fix.Shift);
                Fix dist = Fix.SqrtLongQ16(dsq);
                if (dist >= r || dist.Raw == 0) return false;
                hit = true; nu = du / dist; nv = dv / dist; pen = r - dist;
            }
            if (!hit) return false;
            n = new Vec2(nu * Fix.FromInt(sx), nv * Fix.FromInt(sy));
            return true;
        }
    }
}
