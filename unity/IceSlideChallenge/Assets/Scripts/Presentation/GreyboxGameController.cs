using System.Collections.Generic;
using UnityEngine;
using IceSlide.Application;
using IceSlide.Domain;

namespace IceSlide.Presentation
{
    /// <summary>
    /// Minimal Unity greybox controller for the M0 prototype (Stages P1 = LVL-01-01 and P2 = LVL-02-01).
    /// PLAN: drag from Nivo to aim (direction + power), release to launch; click a Memory Slab / Echo Fountain to arm it.
    /// RUN: deterministic 60 Hz simulation playback (no mid-run input, per DEC-007).
    /// </summary>
    public class GreyboxGameController : MonoBehaviour
    {
        public TextAsset stageP1;
        public TextAsset stageP2;

        private StageDef def;
        private StageSimulation sim;
        private GreyboxRenderer view;

        private float tickAccumulator;
        private float hintTimer;
        private int hintTier;

        private bool aiming;
        private Vector2 aimStartGui;
        private Vector2 aimCurrentGui;
        private int aimElevationDeg;
        private int aimPowerPct;

        public StageDef Def { get { return def; } }
        public StageSimulation Sim { get { return sim; } }
        public bool IsAiming { get { return aiming; } }
        public Vector2 AimStartGui { get { return aimStartGui; } }
        public Vector2 AimCurrentGui { get { return aimCurrentGui; } }
        public int AimElevationDeg { get { return aimElevationDeg; } }
        public int AimPowerPct { get { return aimPowerPct; } }
        public bool HintVisible { get { return hintTimer > 0f; } }
        public string HintText
        {
            get
            {
                if (def == null || def.Hints.Count == 0) return "";
                return def.Hints[Mathf.Clamp(hintTier, 0, def.Hints.Count - 1)];
            }
        }

        void Awake()
        {
            view = gameObject.GetComponent<GreyboxRenderer>();
            if (view == null) view = gameObject.AddComponent<GreyboxRenderer>();
            view.Controller = this;
        }

        void Start()
        {
            LoadStage(stageP1 != null ? stageP1 : stageP2);
        }

        public void LoadStage(TextAsset asset)
        {
            if (asset == null) { Debug.LogError("[Greybox] stage TextAsset is not assigned"); return; }
            def = StageJsonLoader.Load(asset.text);
            List<string> errors = StageValidator.Validate(def);
            if (errors.Count > 0)
                Debug.LogError("[Greybox] stage validation failed (" + def.Id + "): " + string.Join("; ", errors.ToArray()));
            sim = new StageSimulation(def);
            aiming = false;
            tickAccumulator = 0f;
            hintTimer = 0f;
            hintTier = 0;
        }

        public void LoadP1() { LoadStage(stageP1); }
        public void LoadP2() { LoadStage(stageP2); }

        void Update()
        {
            if (def == null || sim == null) return;
            if (hintTimer > 0f) hintTimer -= Time.unscaledDeltaTime;

            if (sim.RunActive)
            {
                // Fixed 60 Hz logic ticks; max 4 catch-up ticks per rendered frame (mechanics.md §4).
                const float dt = 1f / 60f;
                tickAccumulator += Mathf.Min(Time.unscaledDeltaTime, 0.25f);
                int steps = 0;
                while (sim.RunActive && tickAccumulator >= dt && steps < 4)
                {
                    sim.TickRun();
                    tickAccumulator -= dt;
                    steps++;
                }
                if (tickAccumulator > dt * 4f) tickAccumulator = 0f;
                return;
            }

            tickAccumulator = 0f;
            HandlePlanInput();
            HandleHotkeys();
        }

        private void HandlePlanInput()
        {
            Vector2 raw;
            if (GreyboxInput.Down(out raw))
            {
                Vector2 gui = ToGui(raw);
                Vector2 nivoGui = view.WorldToGui(sim.NivoPos);
                if (Vector2.Distance(gui, nivoGui) <= 90f)
                {
                    aiming = true;
                    aimStartGui = gui;
                    aimCurrentGui = gui;
                    UpdateAim();
                }
                else
                {
                    int idx = FindArmableAtGui(gui);
                    if (idx >= 0) TapObject(idx);
                }
            }
            if (aiming && GreyboxInput.Held(out raw))
            {
                aimCurrentGui = ToGui(raw);
                UpdateAim();
            }
            if (aiming && GreyboxInput.Up(out raw))
            {
                aimCurrentGui = ToGui(raw);
                UpdateAim();
                aiming = false;
                if (Vector2.Distance(aimStartGui, aimCurrentGui) >= 16f)
                    sim.Launch(aimElevationDeg, aimPowerPct);
            }
        }

        private void HandleHotkeys()
        {
            if (GreyboxInput.KeyDown("Z")) Undo();
            if (GreyboxInput.KeyDown("R")) RestartStage();
            if (GreyboxInput.KeyDown("H")) ShowHint();
        }

        private int FindArmableAtGui(Vector2 gui)
        {
            float best = 56f;
            int bestIdx = -1;
            for (int i = 0; i < def.Objects.Count; i++)
            {
                StageObject o = def.Objects[i];
                ObjectCategory c = StageKinds.CategoryOf(o.Kind);
                if (!StageKinds.IsEchoSource(c) && !o.PlayerToggle) continue;
                float cx = (o.X + 0.5f) * SimConstants.Tile;
                float cy = (o.Y + 0.5f) * SimConstants.Tile;
                Vector2 guiPos = view.WorldToGui(new Vec2(Fix.FromDouble(cx), Fix.FromDouble(cy)));
                float d = Vector2.Distance(gui, guiPos);
                if (d < best) { best = d; bestIdx = i; }
            }
            return bestIdx;
        }

        private void TapObject(int idx)
        {
            StageObject o = def.Objects[idx];
            ObjectCategory c = StageKinds.CategoryOf(o.Kind);
            if (StageKinds.IsEchoSource(c))
            {
                if (!sim.ToggleArm(o.Uid) && c == ObjectCategory.MemorySlab && !sim.HasRecording(o.Uid))
                    Debug.Log("[Greybox] " + o.Uid + ": no memory yet — record a slide across the slab first");
            }
            else if (o.PlayerToggle)
            {
                sim.ToggleDevice(o.Uid);
            }
        }

        private void UpdateAim()
        {
            float s = view.Scale > 0.0001f ? view.Scale : 1f;
            Vector2 d = aimCurrentGui - aimStartGui;
            float dx = d.x / s;
            float dy = d.y / s; // GUI y grows downward
            float elev = Mathf.Atan2(-dy, dx) * Mathf.Rad2Deg;
            if (elev < 0f) elev = 0f;
            if (elev > 180f) elev = 180f;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            float power = Mathf.Clamp01(len / 220f) * 100f;
            aimElevationDeg = Mathf.RoundToInt(elev);
            aimPowerPct = Mathf.RoundToInt(power);
        }

        public void Undo()
        {
            if (sim == null || sim.RunActive) return;
            sim.Undo();
        }

        public void RestartStage()
        {
            if (sim == null) return;
            sim.Reset();
            aiming = false;
            hintTimer = 0f;
            hintTier = 0;
        }

        public void ShowHint()
        {
            if (def == null) return;
            if (hintTimer <= 0f) hintTier = 0;
            else hintTier = Mathf.Min(hintTier + 1, 2);
            hintTimer = 10f;
        }

        private static Vector2 ToGui(Vector2 inputPos)
        {
            // Legacy input positions are bottom-left origin; IMGUI uses top-left.
            return new Vector2(inputPos.x, Screen.height - inputPos.y);
        }
    }
}
