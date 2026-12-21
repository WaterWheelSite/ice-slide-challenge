using System.Collections.Generic;

namespace IceSlide.Domain
{
    public enum TerrainKind
    {
        Air = 0, IceFloor = 1, SlowFloor = 2, GripFloor = 3, BoostRight = 4, BoostLeft = 5,
        Rock = 6, SlopeUp = 7, SlopeDown = 8, CurveNE = 9, CurveNW = 10, CurveSE = 11, CurveSW = 12, IceBlock = 13
    }

    public enum ObjectCategory
    {
        Other = 0, StartPad = 1, RuneSwitch = 2, PressurePlate = 3, MemorySlab = 4,
        FountainElk = 5, FountainAvalanche = 6, FountainCourier = 7, EchoBridge = 8, EchoDoor = 9,
        CollapsingBridge = 10, ExitCrystal = 11, EchoShard = 12, AvalancheZone = 13,
        FrozenWaterfall = 14, MovingBlock = 15, RotatingPlatform = 16, IceBarrier = 17
    }

    public struct Cell
    {
        public int X;
        public int Y;
        public Cell(int x, int y) { X = x; Y = y; }
    }

    public class StageObject
    {
        public string Uid;
        public string Kind;
        public string ObjId;
        public int X; // anchor cell (for floor-mounted objects: the air cell directly above the floor tile)
        public int Y;
        public List<Cell> Cells = new List<Cell>();
        public List<string> Sockets = new List<string>();
        public List<Cell> PadCells = new List<Cell>();
        public string TimelineId;
        public string Trigger;
        public bool HoldAtEnd;
        public bool PlayerToggle;
        public string LinkedSwitch;
        public int HoldTicks = 48;
        public int ActiveFrom = -1;
        public int ActiveTo = -1;
        // device parameters (M0 build gate)
        public int StateBX;      // moving_block: second anchor cell (defaults to the first anchor)
        public int StateBY;
        public int AngleADeg = 0;     // rotating_platform: beam angle in state A (0 = level)
        public int AngleBDeg = -30;   // rotating_platform: beam angle in state B (negative = rising to the right)
        public int BeamLen = 192;     // rotating_platform: beam length in px (2 cells)
        public int BeamThick = 20;    // rotating_platform: beam thickness in px
    }

    public class EchoZone
    {
        public int MinCol, MaxCol, MinRow, MaxRow;
        public int ActiveFrom, ActiveTo;
    }

    public class EchoTimeline
    {
        public string Id;
        public string Type;
        public int FromX, FromY; // px
        public int ToX, ToY;     // px
        public int TickStart, TickEnd;
        public bool HoldAtEnd;
        public List<EchoZone> Zones = new List<EchoZone>();
    }

    public class SolutionStep
    {
        public int Run;
        public string Action; // launch | arm | toggle
        public int FromCol = -1;
        public int FromRow = -1;
        public int ElevationDeg;
        public int PowerPct;
        public string TargetUid;
    }

    public class StageDef
    {
        public string Id;
        public string Chapter;
        public string Title;
        public string Tier;
        public string Type;
        public string TeachingPurpose;
        public int Cols;
        public int Rows;
        public int Tile = 96;
        public TerrainKind[] Terrain;
        public List<StageObject> Objects = new List<StageObject>();
        public string ExitUid;
        public List<string> ExitSealIds = new List<string>();
        public List<string> EchoSources = new List<string>();
        public List<EchoTimeline> EchoTimelines = new List<EchoTimeline>();
        public List<string> Shards = new List<string>();
        public List<SolutionStep> Solution = new List<SolutionStep>();
        public List<string> Hints = new List<string>();
        public List<string> SchemaErrors = new List<string>();

        public TerrainKind TerrainAt(int col, int row)
        {
            if (col < 0 || row < 0 || col >= Cols || row >= Rows) return TerrainKind.Air;
            return Terrain[col + row * Cols];
        }

        public int ObjectIndex(string uid)
        {
            if (uid == null) return -1;
            for (int i = 0; i < Objects.Count; i++) if (Objects[i].Uid == uid) return i;
            return -1;
        }

        public StageObject ObjectByUid(string uid)
        {
            int i = ObjectIndex(uid);
            return i < 0 ? null : Objects[i];
        }

        public EchoTimeline TimelineById(string id)
        {
            if (id == null) return null;
            for (int i = 0; i < EchoTimelines.Count; i++) if (EchoTimelines[i].Id == id) return EchoTimelines[i];
            return null;
        }
    }

    public static class StageKinds
    {
        public const string StartPad = "start_pad";
        public const string RuneSwitch = "rune_switch";
        public const string PressurePlate = "pressure_plate";
        public const string MemorySlab = "memory_slab";
        public const string FountainElk = "fountain_elk";
        public const string FountainAvalanche = "fountain_ava";
        public const string FountainCourier = "fountain_courier";
        public const string EchoBridge = "echo_bridge";
        public const string EchoDoor = "echo_door";
        public const string CollapsingBridge = "collapsing_bridge";
        public const string ExitCrystal = "exit_crystal";
        public const string EchoShard = "echo_shard";
        public const string AvalancheZone = "avalanche_zone";
        public const string FrozenWaterfall = "frozen_waterfall";
        public const string MovingBlock = "moving_block";
        public const string RotatingPlatform = "rotating_platform";
        public const string IceBarrier = "ice_barrier";

        public static ObjectCategory CategoryOf(string kind)
        {
            switch (kind)
            {
                case StartPad: return ObjectCategory.StartPad;
                case RuneSwitch: return ObjectCategory.RuneSwitch;
                case PressurePlate: return ObjectCategory.PressurePlate;
                case MemorySlab: return ObjectCategory.MemorySlab;
                case FountainElk: case "echo_fountain_elk": return ObjectCategory.FountainElk;
                case FountainAvalanche: case "echo_fountain_ava": case "echo_fountain_avalanche": return ObjectCategory.FountainAvalanche;
                case FountainCourier: case "echo_fountain_courier": return ObjectCategory.FountainCourier;
                case EchoBridge: return ObjectCategory.EchoBridge;
                case EchoDoor: return ObjectCategory.EchoDoor;
                case CollapsingBridge: return ObjectCategory.CollapsingBridge;
                case ExitCrystal: return ObjectCategory.ExitCrystal;
                case EchoShard: return ObjectCategory.EchoShard;
                case AvalancheZone: return ObjectCategory.AvalancheZone;
                case FrozenWaterfall: return ObjectCategory.FrozenWaterfall;
                case MovingBlock: return ObjectCategory.MovingBlock;
                case RotatingPlatform: return ObjectCategory.RotatingPlatform;
                case IceBarrier: return ObjectCategory.IceBarrier;
                default: return ObjectCategory.Other;
            }
        }

        public static bool IsKnownObjectKind(string kind)
        {
            return CategoryOf(kind) != ObjectCategory.Other;
        }

        public static bool IsFountain(ObjectCategory c)
        {
            return c == ObjectCategory.FountainElk || c == ObjectCategory.FountainAvalanche || c == ObjectCategory.FountainCourier;
        }

        public static bool IsEchoSource(ObjectCategory c)
        {
            return c == ObjectCategory.MemorySlab || IsFountain(c);
        }

        public static bool IsFloorTile(TerrainKind k)
        {
            return k == TerrainKind.IceFloor || k == TerrainKind.SlowFloor || k == TerrainKind.GripFloor ||
                   k == TerrainKind.BoostRight || k == TerrainKind.BoostLeft;
        }

        /// <summary>True for floor-mounted trigger objects whose anchor cell is the air cell above a floor tile.</summary>
        public static bool IsFloorMounted(ObjectCategory c)
        {
            return c == ObjectCategory.StartPad || c == ObjectCategory.RuneSwitch || c == ObjectCategory.PressurePlate ||
                   c == ObjectCategory.MemorySlab || IsFountain(c) || c == ObjectCategory.ExitCrystal || c == ObjectCategory.EchoShard;
        }

        public static bool ParseTerrain(char ch, out TerrainKind kind)
        {
            switch (ch)
            {
                case '.': kind = TerrainKind.Air; return true;
                case 'i': kind = TerrainKind.IceFloor; return true;
                case 's': kind = TerrainKind.SlowFloor; return true;
                case 'g': kind = TerrainKind.GripFloor; return true;
                case 'b': kind = TerrainKind.BoostRight; return true;
                case 'B': kind = TerrainKind.BoostLeft; return true;
                case 'r': kind = TerrainKind.Rock; return true;
                case '#': kind = TerrainKind.Rock; return true;
                case '/': kind = TerrainKind.SlopeUp; return true;
                case '\\': kind = TerrainKind.SlopeDown; return true;
                case '1': kind = TerrainKind.CurveNE; return true;
                case '2': kind = TerrainKind.CurveNW; return true;
                case '3': kind = TerrainKind.CurveSE; return true;
                case '4': kind = TerrainKind.CurveSW; return true;
                case 'I': kind = TerrainKind.IceBlock; return true; // M0 extension: solid elastic ice block
                default: kind = TerrainKind.Air; return false;
            }
        }
    }
}
