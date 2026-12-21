namespace IceSlide.Domain
{
    /// <summary>Tuning constants from mechanics.md §3.2 (all ASM until playtested). Units: px, px/s, px/s^2, ticks at 60 Hz.</summary>
    public static class SimConstants
    {
        public const int TickHz = 60;
        public const int SubSteps = 2;
        public const int Tile = 96;
        public const int Radius = 26;
        public const int Gravity = 1800;
        public const int VMax = 1500;
        public const int LaunchMin = 350;
        public const int LaunchMax = 1250;
        public const int SlowDecel = 1400;
        public const int BoostAccel = 1600;
        public const int BoostMinSpeed = 60;
        public const int RestSpeed = 30;
        public const int BarrierBreakSpeed = 450;
        public const int BarrierSpeedPct = 85; // speed x 0.85 after breaking
        public const int CollapseTicks = 48;
        public const int RotatorTicks = 48;
        public const int MoverSpeed = 384;
        public const int MaxRunTicks = 1440;
        public const int SafeReturnTicks = 30;
        public const int LaunchGraceTicks = 12; // M0 build decision (DEC-021): the launch pad does not re-grip during the first 12 ticks
        public const int WorldCatchY = 1152;
        public const int EchoCapacity = 2;
    }
}
