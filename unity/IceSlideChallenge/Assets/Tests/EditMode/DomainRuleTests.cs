using System.Collections.Generic;
using System.IO;
using IceSlide.Application;
using IceSlide.Domain;
using NUnit.Framework;
using UnityEngine;

namespace IceSlide.Tests
{
    /// <summary>
    /// Unity EditMode wrapper around the shared rule checks (SelfTests) and the prototype stage solver replay.
    /// The same checks run headlessly in tools/DomainHarness (compiled with the in-box .NET Framework compiler).
    /// </summary>
    public class DomainRuleTests
    {
        [Test]
        public void AllRuleChecksPass()
        {
            List<CheckResult> results = SelfTests.RunAll();
            Assert.AreEqual(13, results.Count, "rule check count changed — update the expected count deliberately");
            string failures = "";
            for (int i = 0; i < results.Count; i++)
                if (!results[i].Passed) failures += "\n" + results[i].Name + ": " + results[i].Detail;
            Assert.IsTrue(failures.Length == 0, "Rule checks failed:" + failures);
        }

        [Test]
        public void PrototypeStagesValidateAndSolve()
        {
            string dir = Path.Combine(UnityEngine.Application.dataPath, "Data/Stages");
            Assert.IsTrue(Directory.Exists(dir), "Missing stage directory: " + dir);
            string[] files = Directory.GetFiles(dir, "*.json");
            Assert.GreaterOrEqual(files.Length, 2, "Expected at least LVL-01-01 and LVL-02-01");
            for (int f = 0; f < files.Length; f++)
            {
                string name = Path.GetFileName(files[f]);
                if (name != "LVL-01-01.json" && name != "LVL-02-01.json") continue;
                StageDef def = StageJsonLoader.Load(File.ReadAllText(files[f]));
                List<string> errs = StageValidator.Validate(def);
                Assert.AreEqual(0, errs.Count, name + " validation: " + string.Join("; ", errs.ToArray()));
                SolveResult sr = Solver.Solve(def);
                Assert.IsTrue(sr.Won, name + " solver replay failed: " + sr.Summary);
            }
        }
    }
}
