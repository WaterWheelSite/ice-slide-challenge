using System;
using System.Collections.Generic;
using System.IO;
using IceSlide.Application;
using IceSlide.Domain;
using UnityEditor;
using UnityEngine;

namespace IceSlide.EditorTools
{
    /// <summary>Editor-side GAME-SOLVER-01 entry points: validate every stage JSON in Assets/Data/Stages and replay its solution.</summary>
    public static class StageImportMenu
    {
        public const string StageDir = "Assets/Data/Stages";

        [MenuItem("Ice Slide/Validate Stages + Solver Replay")]
        public static void ValidateAllMenu()
        {
            int failures = ValidateAll();
            if (failures > 0) Debug.LogError("[StageSolver] " + failures + " failure(s)");
        }

        /// <summary>Batch-mode entry: Unity -batchmode -executeMethod IceSlide.EditorTools.StageImportMenu.BatchValidateStages</summary>
        public static void BatchValidateStages()
        {
            int failures = ValidateAll();
            EditorApplication.Exit(failures == 0 ? 0 : 1);
        }

        private static int ValidateAll()
        {
            string[] files = Directory.GetFiles(StageDir, "*.json");
            Array.Sort(files, StringComparer.Ordinal);
            int solved = 0;
            int failures = 0;
            for (int f = 0; f < files.Length; f++)
            {
                string name = Path.GetFileName(files[f]);
                StageDef def;
                try { def = StageJsonLoader.Load(File.ReadAllText(files[f])); }
                catch (Exception ex) { Debug.LogError("[StageSolver] FAIL " + name + " load error: " + ex.Message); failures++; continue; }

                List<string> errs = StageValidator.Validate(def);
                if (errs.Count > 0)
                {
                    Debug.LogError("[StageSolver] FAIL " + name + " validation: " + string.Join("; ", errs.ToArray()));
                    failures++;
                    continue;
                }
                SolveResult sr = Solver.Solve(def);
                if (sr.Won)
                {
                    solved++;
                    Debug.Log("[StageSolver] PASS " + def.Id + " \"" + def.Title + "\" - " + sr.Summary);
                    for (int s = 0; s < sr.Steps.Count; s++)
                        Debug.Log("[StageSolver]    step " + sr.Steps[s].StepIndex + " " + sr.Steps[s].Action + " -> " + sr.Steps[s].Message);
                }
                else
                {
                    failures++;
                    Debug.LogError("[StageSolver] FAIL " + def.Id + " - " + sr.Summary);
                }
            }
            Debug.Log("[StageSolver] solved " + solved + "/" + files.Length + ", failures: " + failures);
            return failures;
        }
    }
}
