using UnityEngine;
using IceSlide.Domain;

namespace IceSlide.Presentation
{
    /// <summary>
    /// IMGUI greybox renderer for the M0 prototype (TEMP-ASSET placeholders replaced by coloured cells and labels;
    /// no prefabs, sprites, Addressables or UI toolkit required). Draws the deterministic simulation state each frame.
    /// </summary>
    public class GreyboxRenderer : MonoBehaviour
    {
        public GreyboxGameController Controller;

        private Texture2D white;
        private GUIStyle labelStyle;
        private float scale = 1f;
        private Rect worldRect;
        private const float HudTop = 64f;
        private const float HudBottom = 84f;

        public float Scale { get { return scale; } }

        public Vector2 WorldToGui(Vec2 p)
        {
            return new Vector2(worldRect.x + (float)p.X.ToDouble() * scale, worldRect.y + (float)p.Y.ToDouble() * scale);
        }

        void EnsureResources()
        {
            if (white == null)
            {
                white = new Texture2D(1, 1);
                white.SetPixel(0, 0, Color.white);
                white.Apply();
            }
            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label);
                labelStyle.wordWrap = false;
                labelStyle.clipping = TextClipping.Clip;
            }
        }

        void OnGUI()
        {
            EnsureResources();
            GreyboxGameController c = Controller;
            if (c == null || c.Def == null || c.Sim == null) return;
            StageDef def = c.Def;
            StageSimulation sim = c.Sim;

            DrawRect(new Rect(0, 0, Screen.width, Screen.height), new Color32(11, 27, 46, 255));

            float availW = Screen.width - 32f;
            float availH = Screen.height - HudTop - HudBottom;
            float worldW = def.Cols * (float)SimConstants.Tile;
            float worldH = def.Rows * (float)SimConstants.Tile;
            scale = Mathf.Min(availW / worldW, availH / worldH);
            worldRect = new Rect((Screen.width - worldW * scale) * 0.5f, HudTop + (availH - worldH * scale) * 0.5f, worldW * scale, worldH * scale);
            DrawRect(worldRect, new Color32(18, 48, 77, 255));

            DrawTerrain(def);
            DrawObjects(def, sim);
            DrawEchoes(sim);
            DrawNivo(sim);
            DrawAim(c);
            DrawHud(c, def, sim);
        }

        private void DrawTerrain(StageDef def)
        {
            for (int r = 0; r < def.Rows; r++)
            {
                for (int col = 0; col < def.Cols; col++)
                {
                    TerrainKind k = def.TerrainAt(col, r);
                    if (k == TerrainKind.Air) continue;
                    Rect cell = CellGuiRect(col, r);
                    DrawRect(cell, TerrainColor(k));
                    if (k == TerrainKind.SlopeUp) DrawLabel(cell, "/", Color.white, 20);
                    else if (k == TerrainKind.SlopeDown) DrawLabel(cell, "\\", Color.white, 20);
                    else if (k == TerrainKind.CurveNE) DrawLabel(cell, "NE", Color.white, 11);
                    else if (k == TerrainKind.CurveNW) DrawLabel(cell, "NW", Color.white, 11);
                    else if (k == TerrainKind.CurveSE) DrawLabel(cell, "SE", Color.white, 11);
                    else if (k == TerrainKind.CurveSW) DrawLabel(cell, "SW", Color.white, 11);
                    else if (k == TerrainKind.GripFloor) DrawLabel(cell, "g", Color.white, 11);
                    else if (k == TerrainKind.SlowFloor) DrawLabel(cell, "s", Color.white, 11);
                    else if (k == TerrainKind.BoostRight || k == TerrainKind.BoostLeft) DrawLabel(cell, "b", Color.white, 11);
                }
            }
        }

        private void DrawObjects(StageDef def, StageSimulation sim)
        {
            for (int i = 0; i < def.Objects.Count; i++)
            {
                StageObject o = def.Objects[i];
                ObjectCategory cat = StageKinds.CategoryOf(o.Kind);
                if (o.Cells != null && o.Cells.Count > 0 && cat != ObjectCategory.EchoShard)
                {
                    for (int k = 0; k < o.Cells.Count; k++)
                        DrawRect(CellGuiRect(o.Cells[k].X, o.Cells[k].Y), new Color32(159, 232, 255, 90));
                }
                Rect cell = CellGuiRect(o.X, o.Y);
                switch (cat)
                {
                    case ObjectCategory.StartPad:
                        DrawLabel(cell, "START", new Color32(255, 200, 87, 255), 11);
                        break;
                    case ObjectCategory.RuneSwitch:
                        DrawRect(cell, sim.IsRuneOn(o.Uid) ? new Color32(255, 209, 102, 205) : new Color32(127, 168, 196, 140));
                        DrawLabel(cell, "RUNE", Color.white, 11);
                        break;
                    case ObjectCategory.PressurePlate:
                        DrawRect(cell, new Color32(127, 168, 196, 150));
                        DrawLabel(cell, "PLATE", Color.white, 11);
                        break;
                    case ObjectCategory.MemorySlab:
                        DrawRect(cell, sim.IsArmed(o.Uid) ? new Color32(255, 209, 102, 215) : (sim.HasRecording(o.Uid) ? new Color32(159, 232, 255, 205) : new Color32(111, 168, 220, 140)));
                        DrawLabel(cell, sim.IsArmed(o.Uid) ? "SLAB*" : "SLAB", new Color32(26, 35, 51, 255), 11);
                        break;
                    case ObjectCategory.FountainElk:
                    case ObjectCategory.FountainAvalanche:
                    case ObjectCategory.FountainCourier:
                        DrawRect(cell, sim.IsArmed(o.Uid) ? new Color32(255, 209, 102, 205) : new Color32(111, 168, 220, 140));
                        DrawLabel(cell, "ECHO", new Color32(26, 35, 51, 255), 11);
                        break;
                    case ObjectCategory.ExitCrystal:
                        DrawRect(cell, new Color32(255, 209, 102, 205));
                        DrawLabel(cell, "EXIT", new Color32(26, 35, 51, 255), 12);
                        break;
                    case ObjectCategory.EchoShard:
                        if (!sim.IsShardTaken(o.Uid))
                        {
                            Rect s = new Rect(cell.x + cell.width * 0.3f, cell.y + cell.height * 0.3f, cell.width * 0.4f, cell.height * 0.4f);
                            DrawRect(s, new Color32(255, 226, 154, 255));
                        }
                        break;
                    case ObjectCategory.EchoDoor:
                        DrawRect(cell, new Color32(75, 127, 166, 175));
                        DrawLabel(cell, "DOOR", Color.white, 11);
                        break;
                    case ObjectCategory.CollapsingBridge:
                        DrawRect(cell, sim.IsBridgeCollapsed(o.Uid) ? new Color32(58, 90, 120, 70) : new Color32(191, 233, 255, 180));
                        break;
                    case ObjectCategory.IceBarrier:
                        if (!sim.IsBarrierBroken(o.Uid))
                        {
                            DrawRect(cell, new Color32(191, 233, 255, 185));
                            DrawLabel(cell, "BAR", Color.white, 11);
                        }
                        break;
                }
            }
        }

        private void DrawEchoes(StageSimulation sim)
        {
            System.Collections.Generic.List<EchoView> echoes = sim.GetEchoViews();
            for (int i = 0; i < echoes.Count; i++)
            {
                if (!echoes[i].Visible) continue;
                Vector2 p = WorldToGui(echoes[i].Pos);
                float size = 40f * scale;
                DrawRect(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), new Color32(159, 232, 255, 160));
                DrawLabel(new Rect(p.x - 30f, p.y - 12f, 60f, 24f), "echo", Color.white, 11);
            }
        }

        private void DrawNivo(StageSimulation sim)
        {
            Vector2 p = WorldToGui(sim.NivoPos);
            float size = 44f * scale;
            DrawRect(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), new Color32(255, 158, 94, 255));
            DrawLabel(new Rect(p.x - 20f, p.y - 12f, 40f, 24f), "N", new Color32(26, 35, 51, 255), 16);
        }

        private void DrawAim(GreyboxGameController c)
        {
            if (!c.IsAiming) return;
            DrawLine(c.AimStartGui, c.AimCurrentGui, new Color32(159, 232, 255, 255), 4f);
            DrawLabel(new Rect(c.AimCurrentGui.x - 90f, c.AimCurrentGui.y - 36f, 180f, 24f), "elev " + c.AimElevationDeg + " deg, power " + c.AimPowerPct + "%", Color.white, 14);
        }

        private void DrawHud(GreyboxGameController c, StageDef def, StageSimulation sim)
        {
            string mode = sim.RunActive ? "RUN" : "PLAN";
            string status = def.Id + "  " + def.Title + "   |   mode: " + mode + "   |   tick: " + sim.RunTick + "   |   armed: " + sim.ArmedCount;
            if (sim.LastSummary != null && !sim.RunActive)
                status += "   |   last run: " + sim.LastSummary.EndKind + " (tick " + sim.LastSummary.EndTick + ")   |   chain: " + sim.LastSummary.ChainEvents;
            DrawLabel(new Rect(16f, 8f, Screen.width - 32f, 26f), status, new Color32(242, 250, 255, 255), 17);
            string tip = sim.RunActive ? "Run in progress - deterministic playback"
                : (sim.StageComplete ? "Stage complete - Restart or switch stage"
                : "Drag from Nivo to aim, release to launch. Click SLAB/ECHO to arm. Z undo, R restart, H hint.");
            DrawLabel(new Rect(16f, 34f, Screen.width - 32f, 22f), tip, new Color32(184, 212, 232, 255), 14);

            float y = Screen.height - HudBottom + 20f;
            float x = 24f;
            if (GUI.Button(new Rect(x, y, 120f, 48f), "Undo (Z)")) c.Undo();
            x += 132f;
            if (GUI.Button(new Rect(x, y, 130f, 48f), "Restart (R)")) c.RestartStage();
            x += 142f;
            if (GUI.Button(new Rect(x, y, 120f, 48f), "Hint (H)")) c.ShowHint();
            x += 132f;
            if (GUI.Button(new Rect(x, y, 110f, 48f), "Stage P1")) c.LoadP1();
            x += 122f;
            if (GUI.Button(new Rect(x, y, 110f, 48f), "Stage P2")) c.LoadP2();

            if (c.HintVisible)
            {
                Rect hintRect = new Rect(24f, Screen.height - HudBottom - 70f, Mathf.Min(Screen.width - 48f, 1100f), 56f);
                DrawRect(hintRect, new Color32(26, 66, 102, 235));
                DrawLabel(hintRect, "Hint: " + c.HintText, Color.white, 16);
            }
            if (sim.StageComplete)
            {
                Rect box = new Rect(Screen.width * 0.5f - 260f, Screen.height * 0.5f - 100f, 520f, 190f);
                DrawRect(box, new Color32(26, 66, 102, 245));
                DrawLabel(new Rect(box.x, box.y + 18f, box.width, 40f), "STAGE COMPLETE", new Color32(255, 200, 87, 255), 28);
                DrawLabel(new Rect(box.x + 20f, box.y + 66f, box.width - 40f, 100f), def.Id + " - " + def.Title, Color.white, 16);
            }
        }

        private Rect CellGuiRect(int col, int row)
        {
            float t = SimConstants.Tile * scale;
            return new Rect(worldRect.x + col * t, worldRect.y + row * t, t, t);
        }

        private static Color TerrainColor(TerrainKind k)
        {
            switch (k)
            {
                case TerrainKind.IceFloor: return new Color32(191, 233, 255, 255);
                case TerrainKind.SlowFloor: return new Color32(232, 238, 242, 255);
                case TerrainKind.GripFloor: return new Color32(46, 124, 153, 255);
                case TerrainKind.BoostRight: return new Color32(179, 136, 255, 255);
                case TerrainKind.BoostLeft: return new Color32(179, 136, 255, 255);
                case TerrainKind.Rock: return new Color32(107, 122, 140, 255);
                case TerrainKind.SlopeUp: return new Color32(140, 205, 239, 255);
                case TerrainKind.SlopeDown: return new Color32(140, 205, 239, 255);
                case TerrainKind.CurveNE: case TerrainKind.CurveNW: case TerrainKind.CurveSE: case TerrainKind.CurveSW: return new Color32(140, 205, 239, 255);
                case TerrainKind.IceBlock: return new Color32(140, 203, 239, 255);
                default: return new Color32(18, 48, 77, 255);
            }
        }

        private void DrawRect(Rect r, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(r, white);
            GUI.color = old;
        }

        private void DrawLabel(Rect r, string text, Color color, int fontSize)
        {
            labelStyle.fontSize = fontSize;
            labelStyle.alignment = TextAnchor.MiddleCenter;
            labelStyle.normal.textColor = color;
            GUI.Label(r, text, labelStyle);
        }

        private void DrawLine(Vector2 a, Vector2 b, Color color, float thickness)
        {
            Vector2 d = b - a;
            float len = d.magnitude;
            if (len < 0.01f) return;
            Matrix4x4 old = GUI.matrix;
            float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            GUIUtility.RotateAroundPivot(angle, a);
            DrawRect(new Rect(a.x, a.y - thickness * 0.5f, len, thickness), color);
            GUI.matrix = old;
        }
    }
}
