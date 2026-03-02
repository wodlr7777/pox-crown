using PoxAndCrown.Runtime.Domain;
using UnityEngine;

namespace PoxAndCrown.Runtime.Data
{
    [CreateAssetMenu(
        fileName = "LawDefinition",
        menuName = "PoxAndCrown/Data/Law Definition")]
    public class LawDefinitionSO : ScriptableObject
    {
        [SerializeField] private string _lawId = string.Empty;
        [SerializeField] private string _displayName = string.Empty;
        [SerializeField] private ResourceCost _weeklyHdlCost = new ResourceCost(1, 0, 0);
        [SerializeField] private int _ingressModifier;
        [SerializeField] private int _spreadModifier;
        [SerializeField] private int _complianceModifier;

        public string LawId => _lawId;
        public string DisplayName => _displayName;
        public ResourceCost WeeklyHdlCost => _weeklyHdlCost;
        public int IngressModifier => _ingressModifier;
        public int SpreadModifier => _spreadModifier;
        public int ComplianceModifier => _complianceModifier;

        public static LawDefinitionSO CreateForTests(
            string lawId,
            string displayName,
            ResourceCost weeklyCost,
            int ingressModifier,
            int spreadModifier,
            int complianceModifier)
        {
            LawDefinitionSO asset = CreateInstance<LawDefinitionSO>();
            asset._lawId = lawId;
            asset._displayName = displayName;
            asset._weeklyHdlCost = weeklyCost;
            asset._ingressModifier = ingressModifier;
            asset._spreadModifier = spreadModifier;
            asset._complianceModifier = complianceModifier;
            return asset;
        }
    }
}

