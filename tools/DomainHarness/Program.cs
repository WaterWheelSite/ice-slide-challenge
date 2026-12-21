using System;
using System.Collections.Generic;
using System.IO;
using IceSlide.Application;
using IceSlide.Domain;

namespace IceSlide.Harness
{
    /// <summary>
    /// Headless domain harness for the M0 build gate. Compiles the same Domain/Application sources the Unity project uses
    /// (with the in-box .NET Framework C# compiler, no Unity needed) and executes rule checks + stage validation + solver replay.
    /// </summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            int failed = 0;
            int passed = 0;
            Console.WriteLine("== Ice Slide Challenge - Domain Harness (M0 build gate) ==");
            Console.WriteLine("Runtime: .NET Framework " + Environment.Version + ", " + (IntPtr.Size * 8) + "-bit, " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") + " UTC");
            Console.WriteLine();

            Console.WriteLine("-- Rule checks (IceSlide.Domain.SelfTests) --");
            List<CheckResult> checks = SelfTests.RunAll();
            for (int i = 0; i < checks.Count; i++)
            {
                CheckResult c = checks[i];
                Console.WriteLine((c.Passed ? "PASS " : "FAIL ") + c.Name + " - " + c.Detail);
                if (c.Passed) passed++; else failed++;
            }
            Console.WriteLine("Rule checks: " + (checks.Count - (failed)) + "/" + checks.Count + " passed");
            Console.WriteLine();

            string dir = args.Length > 0 ? args[0] : "unity/IceSlideChallenge/Assets/Data/Stages";
            Console.WriteLine("-- Stage validation + solver replay: " + dir + " --");
            if (!Directory.Exists(dir))
            {
                Console.WriteLine("FAIL stage directory not found");
                failed++;
            }
            else
            {
                string[] files = Directory.GetFiles(dir, "*.json");
                Array.Sort(files, StringComparer.Ordinal);
                int solved = 0;
                for (int f = 0; f < files.Length; f++)
                {
                    string name = Path.GetFileName(files[f]);
                    StageDef def;
                    try { def = StageJsonLoader.Load(File.ReadAllText(files[f])); }
                    catch (Exception ex) { Console.WriteLine("FAIL " + name + " - load error: " + ex.Message); failed++; continue; }

                    List<string> errs = StageValidator.Validate(def);
                    if (errs.Count > 0)
                    {
                        Console.WriteLine("FAIL " + name + " - validation: " + string.Join("; ", errs.ToArray()));
                        failed++;
                        continue;
                    }
                    List<string> unsupported = StageValidator.PrototypeUnsupportedKinds(def);
                    SolveResult sr = Solver.Solve(def);
                    Console.WriteLine((sr.Won ? "PASS " : "FAIL ") + def.Id + " \"" + def.Title + "\" - " + sr.Summary +
                        (unsupported.Count > 0 ? " | kinds not simulated in M0: " + string.Join(",", unsupported.ToArray()) : ""));
                    for (int s = 0; s < sr.Steps.Count; s++)
                    {
                        SolveStepResult st = sr.Steps[s];
                        if (st.Action == "launch")
                            Console.WriteLine("   step " + st.StepIndex + " launch elev=" + st.ElevationDeg + " power=" + st.PowerPct + " -> " + st.Message);
                        else
                            Console.WriteLine("   step " + st.StepIndex + " " + st.Action + " -> " + st.Message);
                    }
                    if (sr.Won) solved++; else failed++;
                }
                Console.WriteLine("Stages solved: " + solved + "/" + files.Length);
            }

            Console.WriteLine();
            Console.WriteLine(failed == 0 ? "RESULT: PASS" : "RESULT: FAIL (" + failed + " failure(s))");
            return failed == 0 ? 0 : 1;
        }
    }
}
