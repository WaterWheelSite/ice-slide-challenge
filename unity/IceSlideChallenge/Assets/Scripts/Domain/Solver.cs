using System.Collections.Generic;

namespace IceSlide.Domain
{
    public class SolveStepResult
    {
        public int StepIndex;
        public string Action;
        public string TargetUid;
        public int ElevationDeg;
        public int PowerPct;
        public RunSummary Run;
        public bool Ok;
        public string Message;
    }

    public class SolveResult
    {
        public bool Won;
        public bool Completed;
        public List<SolveStepResult> Steps = new List<SolveStepResult>();
        public string Summary;
    }

    /// <summary>Headless solution replay (GAME-SOLVER-01): executes solution.steps through the same domain code the runtime uses.</summary>
    public static class Solver
    {
        public static SolveResult Solve(StageDef def)
        {
            SolveResult result = new SolveResult();
            StageSimulation sim = new StageSimulation(def);
            string lastProblem = null;
            int launchCount = 0;

            for (int i = 0; i < def.Solution.Count; i++)
            {
                SolutionStep st = def.Solution[i];
                SolveStepResult sr = new SolveStepResult();
                sr.StepIndex = i;
                sr.Action = st.Action;
                sr.TargetUid = st.TargetUid;
                sr.ElevationDeg = st.ElevationDeg;
                sr.PowerPct = st.PowerPct;
                sr.Ok = false;

                if (st.Action == "launch")
                {
                    launchCount++;
                    if (st.FromCol >= 0 && (st.FromCol != sim.LastGripTileX || st.FromRow != sim.LastGripTileY))
                        sr.Message = "from_cell (" + st.FromCol + "," + st.FromRow + ") differs from current grip tile (" + sim.LastGripTileX + "," + sim.LastGripTileY + ")";
                    if (!sim.Launch(st.ElevationDeg, st.PowerPct))
                    {
                        sr.Message = "launch rejected (Nivo is not on a grip surface)";
                        lastProblem = sr.Message;
                    }
                    else
                    {
                        RunSummary run = sim.RunToEnd();
                        sr.Run = run;
                        sr.Ok = run != null;
                        if (run != null)
                        {
                            sr.Message = "end=" + run.EndKind + " tick=" + run.EndTick + " chain=" + run.ChainEvents +
                                         " runes=" + run.RunesLit.Count + " shards=" + run.ShardsCollected.Count +
                                         " recordings=" + run.RecordingsStored.Count + " echoes=" + run.EchoesStarted.Count +
                                         (run.Won ? " WON" : (run.SealedNudge ? " (sealed nudge)" : ""));
                        }
                    }
                }
                else if (st.Action == "arm")
                {
                    sr.Ok = sim.ToggleArm(st.TargetUid);
                    sr.Message = sr.Ok ? "armed " + st.TargetUid : "arm rejected: " + st.TargetUid;
                }
                else if (st.Action == "toggle")
                {
                    sr.Ok = sim.ToggleDevice(st.TargetUid);
                    sr.Message = sr.Ok ? "toggled " + st.TargetUid : "toggle rejected: " + st.TargetUid;
                }
                else
                {
                    sr.Message = "unknown action: " + st.Action;
                }

                if (!sr.Ok && sr.Message != null) lastProblem = sr.Message;
                result.Steps.Add(sr);
            }

            result.Completed = sim.StageComplete;
            result.Won = sim.StageComplete;
            result.Summary = result.Won
                ? "WIN in " + launchCount + " run(s); stage complete"
                : "NOT solved" + (lastProblem != null ? " — " + lastProblem : "");
            return result;
        }

        public static RunSummary ReplayLaunch(StageDef def, int elevationDeg, int powerPct)
        {
            StageSimulation sim = new StageSimulation(def);
            sim.Launch(elevationDeg, powerPct);
            return sim.RunToEnd();
        }
    }
}
