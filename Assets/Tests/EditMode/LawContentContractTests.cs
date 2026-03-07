using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using UnityEditor;

namespace PoxAndCrown.Tests.EditMode
{
    public class LawContentContractTests
    {
        private readonly struct LawSpec
        {
            public LawSpec(int hCost, int dCost, int lCost, int ingress, int spread, int compliance)
            {
                HCost = hCost;
                DCost = dCost;
                LCost = lCost;
                Ingress = ingress;
                Spread = spread;
                Compliance = compliance;
            }

            public int HCost { get; }
            public int DCost { get; }
            public int LCost { get; }
            public int Ingress { get; }
            public int Spread { get; }
            public int Compliance { get; }
        }

        private const string LawsFolder = "Assets/Data/Laws";

        private static readonly IReadOnlyDictionary<string, LawSpec> ExpectedLawSpecs =
            new Dictionary<string, LawSpec>(StringComparer.Ordinal)
            {
                ["LAW_PORT_QUARANTINE"] = new LawSpec(1, 0, 0, -8, -2, -2),
                ["LAW_MARKET_CURFEW"] = new LawSpec(0, 1, 0, -1, -7, -4),
                ["LAW_BURIAL_PROTOCOL"] = new LawSpec(0, 0, 1, 0, -5, 1),
                ["LAW_TRAVEL_PERMIT"] = new LawSpec(1, 1, 0, -6, -2, -1),
                ["LAW_RELIEF_GRAIN"] = new LawSpec(0, 1, 1, 1, -1, 6),
                ["LAW_GATHERING_BAN"] = new LawSpec(1, 0, 1, 0, -6, -3),
                ["LAW_WHARF_INSPECTION"] = new LawSpec(0, 1, 1, -4, -1, -2),
                ["LAW_WAREHOUSE_SEAL"] = new LawSpec(1, 1, 1, -2, -4, -3),
                ["LAW_GUILD_PATROL"] = new LawSpec(0, 0, 2, -1, -3, -2),
                ["LAW_PRICE_CAP"] = new LawSpec(0, 2, 0, 0, -1, 4),
                ["LAW_TAX_DEFERRAL"] = new LawSpec(0, 1, 1, 1, 0, 5),
                ["LAW_PUBLIC_WORK_GANG"] = new LawSpec(1, 0, 1, 0, -4, -1)
            };

        [Test]
        public void Laws_HasTwelveDefinitions_WithRequiredIds()
        {
            List<LawDefinitionSO> laws = LoadLaws();

            Assert.AreEqual(12, laws.Count);
            CollectionAssert.AreEquivalent(ExpectedLawSpecs.Keys.ToArray(), laws.Select(law => law.LawId).ToArray());
        }

        [Test]
        public void Laws_HaveUniqueIds()
        {
            List<LawDefinitionSO> laws = LoadLaws();
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < laws.Count; i++)
            {
                Assert.IsTrue(ids.Add(laws[i].LawId), $"중복 법안 ID: {laws[i].LawId}");
            }
        }

        [Test]
        public void Laws_AllConsumeAtLeastOneHdl()
        {
            List<LawDefinitionSO> laws = LoadLaws();

            for (int i = 0; i < laws.Count; i++)
            {
                Assert.IsTrue(laws[i].WeeklyHdlCost.IsAnyPositive(), laws[i].LawId);
            }
        }

        [Test]
        public void Laws_Matrix_MatchesExpectedSpec()
        {
            Dictionary<string, LawDefinitionSO> lawsById = LoadLaws()
                .ToDictionary(law => law.LawId, law => law, StringComparer.Ordinal);

            foreach (KeyValuePair<string, LawSpec> expected in ExpectedLawSpecs)
            {
                Assert.IsTrue(lawsById.TryGetValue(expected.Key, out LawDefinitionSO law), expected.Key);
                Assert.AreEqual(expected.Value.HCost, law.WeeklyHdlCost.H, $"{expected.Key}:H");
                Assert.AreEqual(expected.Value.DCost, law.WeeklyHdlCost.D, $"{expected.Key}:D");
                Assert.AreEqual(expected.Value.LCost, law.WeeklyHdlCost.L, $"{expected.Key}:L");
                Assert.AreEqual(expected.Value.Ingress, law.IngressModifier, $"{expected.Key}:Ingress");
                Assert.AreEqual(expected.Value.Spread, law.SpreadModifier, $"{expected.Key}:Spread");
                Assert.AreEqual(expected.Value.Compliance, law.ComplianceModifier, $"{expected.Key}:Compliance");
            }
        }

        private static List<LawDefinitionSO> LoadLaws()
        {
            string[] guids = AssetDatabase.FindAssets("t:LawDefinitionSO", new[] { LawsFolder });
            List<LawDefinitionSO> laws = new List<LawDefinitionSO>(guids.Length);
            for (int i = 0; i < guids.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                LawDefinitionSO law = AssetDatabase.LoadAssetAtPath<LawDefinitionSO>(assetPath);
                if (law != null)
                {
                    laws.Add(law);
                }
            }

            laws.Sort((left, right) => string.Compare(left.LawId, right.LawId, StringComparison.Ordinal));
            return laws;
        }
    }
}
