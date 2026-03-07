using System.Collections.Generic;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Events;
using UnityEditor;
using UnityEngine;

namespace PoxAndCrown.Editor
{
    public static class BlueprintDataBootstrapper
    {
        private const string RootPath = "Assets/Data";
        private const string LawsPath = "Assets/Data/Laws";
        private const string EventsPath = "Assets/Data/Events/PortChainA";
        private const string ProvincesPath = "Assets/Data/Provinces";
        private const string PortChainId = "PORT_CHAIN_A";

        private static readonly IReadOnlyList<PortCardSpec> PortCardSpecs = new List<PortCardSpec>
        {
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_01",
                true,
                new ChoiceSpec("A", "봉쇄 우선", "PORT_CHAIN_A_CARD_02", EventEffectType.AdjustInfectionPressure, -5, 1, 0, 0),
                new ChoiceSpec("B", "물류 우선", "PORT_CHAIN_A_CARD_03", EventEffectType.AdjustCompliance, 4, 0, 1, 0)),
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_02",
                false,
                new ChoiceSpec("A", "선박 격리", "PORT_CHAIN_A_CARD_04", EventEffectType.AdjustInfectionPressure, -4, 1, 0, 1),
                new ChoiceSpec("B", "검문 완화", "PORT_CHAIN_A_CARD_05", EventEffectType.AdjustCompliance, 3, 0, 1, 0)),
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_03",
                false,
                new ChoiceSpec("A", "항만 통제", "PORT_CHAIN_A_CARD_05", EventEffectType.AdjustInfectionPressure, -3, 1, 1, 0),
                new ChoiceSpec("B", "상인 협의", "PORT_CHAIN_A_CARD_06", EventEffectType.AdjustInfectionPressure, -1, 0, 1, 0)),
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_04",
                false,
                new ChoiceSpec("A", "군경 투입", "PORT_CHAIN_A_CARD_07", EventEffectType.AdjustCompliance, -4, 0, 0, 1),
                new ChoiceSpec("B", "길드 자치", "PORT_CHAIN_A_CARD_08", EventEffectType.AdjustCompliance, 2, 0, 1, 0)),
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_05",
                false,
                new ChoiceSpec("A", "검역선 확대", "PORT_CHAIN_A_CARD_08", EventEffectType.AdjustInfectionPressure, -4, 1, 1, 0),
                new ChoiceSpec("B", "항구 분산", "PORT_CHAIN_A_CARD_09", EventEffectType.AdjustCompliance, 5, 0, 1, 1)),
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_06",
                false,
                new ChoiceSpec("A", "야간 통행 금지", "PORT_CHAIN_A_CARD_09", EventEffectType.AdjustInfectionPressure, -2, 1, 0, 0),
                new ChoiceSpec("B", "시장 시간제", "PORT_CHAIN_A_CARD_07", EventEffectType.AdjustCompliance, 4, 0, 2, 0)),
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_07",
                false,
                new ChoiceSpec("A", "강제 격리", "PORT_CHAIN_A_CARD_10", EventEffectType.AdjustInfectionPressure, -5, 2, 0, 1),
                new ChoiceSpec("B", "자율 신고", "PORT_CHAIN_A_CARD_10", EventEffectType.AdjustCompliance, 2, 0, 1, 1)),
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_08",
                false,
                new ChoiceSpec("A", "창고 봉쇄", "PORT_CHAIN_A_CARD_10", EventEffectType.AdjustInfectionPressure, -3, 1, 1, 1),
                new ChoiceSpec("B", "분산 적재", "PORT_CHAIN_A_CARD_10", EventEffectType.AdjustCompliance, 6, 0, 2, 1)),
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_09",
                false,
                new ChoiceSpec("A", "선원 이동 차단", "PORT_CHAIN_A_CARD_10", EventEffectType.AdjustInfectionPressure, -4, 2, 0, 0),
                new ChoiceSpec("B", "증명서 통행", "PORT_CHAIN_A_CARD_10", EventEffectType.AdjustInfectionPressure, -1, 0, 1, 1)),
            new PortCardSpec(
                "PORT_CHAIN_A_CARD_10",
                false,
                new ChoiceSpec("A", "전면 봉쇄", string.Empty, EventEffectType.AdjustInfectionPressure, -6, 2, 1, 1),
                new ChoiceSpec("B", "단계 완화", string.Empty, EventEffectType.AdjustCompliance, 7, 0, 2, 2))
        };

        [MenuItem("PoxAndCrown/데이터/BP-6 데이터 생성")]
        public static void GenerateBp6Data()
        {
            EnsureFolder("Assets", "Data");
            EnsureFolder("Assets/Data", "Laws");
            EnsureFolder("Assets/Data", "Events");
            EnsureFolder("Assets/Data/Events", "PortChainA");
            EnsureFolder("Assets/Data", "Provinces");

            CreateLaw("LAW_PORT_QUARANTINE", "항만 검역령", 1, 0, 0, -8, -2, -2);
            CreateLaw("LAW_MARKET_CURFEW", "시장 통행 제한", 0, 1, 0, -1, -7, -4);
            CreateLaw("LAW_BURIAL_PROTOCOL", "매장 절차 표준화", 0, 0, 1, 0, -5, 1);
            CreateLaw("LAW_TRAVEL_PERMIT", "이동 허가증 제도", 1, 1, 0, -6, -2, -1);
            CreateLaw("LAW_RELIEF_GRAIN", "구휼 곡물 배급", 0, 1, 1, 1, -1, 6);
            CreateLaw("LAW_GATHERING_BAN", "종교 집회 제한", 1, 0, 1, 0, -6, -3);
            CreateLaw("LAW_WHARF_INSPECTION", "부두 장부 감사", 0, 1, 1, -4, -1, -2);
            CreateLaw("LAW_WAREHOUSE_SEAL", "창고 봉쇄령", 1, 1, 1, -2, -4, -3);
            CreateLaw("LAW_GUILD_PATROL", "길드 순찰 인가", 0, 0, 2, -1, -3, -2);
            CreateLaw("LAW_PRICE_CAP", "생필품 상한가", 0, 2, 0, 0, -1, 4);
            CreateLaw("LAW_TAX_DEFERRAL", "세금 징수 유예", 0, 1, 1, 1, 0, 5);
            CreateLaw("LAW_PUBLIC_WORK_GANG", "부역 정비대", 1, 0, 1, 0, -4, -1);

            for (int i = 0; i < PortCardSpecs.Count; i++)
            {
                CreatePortEventCard(PortCardSpecs[i]);
            }

            for (int i = 1; i <= 20; i++)
            {
                bool isPort = i <= 5;
                string id = isPort ? $"P-PORT-{i:D2}" : $"P-INLAND-{(i - 5):D2}";
                string name = isPort ? $"항만 주 {i}" : $"내륙 주 {i - 5}";
                int[] population = isPort
                    ? new[] { 6000 + i * 200, 2800 + i * 120, 1800 + i * 100, 900 + i * 60 }
                    : new[] { 4200 + i * 160, 2600 + i * 100, 1700 + i * 90, 850 + i * 50 };
                float urbanization = isPort ? 65f + i : 38f + (i % 6) * 3f;
                float density = isPort ? 60f + i * 2f : 30f + (i % 8) * 5f;
                float sanitation = isPort ? 35f + (i % 5) * 5f : 25f + (i % 7) * 4f;
                float tradeExposure = isPort ? 65f + (i % 5) * 6f : 15f + (i % 7) * 4f;
                float mobility = isPort ? 50f + (i % 5) * 6f : 30f + (i % 7) * 4f;
                float compliance = 45f + (i % 5) * 5f;
                int isolation = isPort ? 3 + (i % 5) : 2 + (i % 4);
                int care = isPort ? 4 + (i % 5) : 2 + (i % 4);
                int burial = isPort ? 3 + (i % 4) : 1 + (i % 4);

                CreateProvince(
                    id,
                    name,
                    population,
                    urbanization,
                    Mathf.Clamp(density, 25f, 85f),
                    Mathf.Clamp(sanitation, 20f, 70f),
                    Mathf.Clamp(tradeExposure, 15f, 90f),
                    Mathf.Clamp(mobility, 20f, 85f),
                    Mathf.Clamp(compliance, 45f, 65f),
                    Mathf.Clamp(isolation, 1, 8),
                    Mathf.Clamp(care, 1, 8),
                    Mathf.Clamp(burial, 1, 8),
                    isPort,
                    BuildAdjacentIds(i));
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("BP-6 데이터 생성이 완료되었습니다.");
        }

        private static void CreateLaw(
            string lawId,
            string displayName,
            int hCost,
            int dCost,
            int lCost,
            int ingress,
            int spread,
            int compliance)
        {
            string assetPath = $"{LawsPath}/{lawId}.asset";
            LawDefinitionSO asset = LoadOrCreate<LawDefinitionSO>(assetPath);
            SerializedObject serialized = new SerializedObject(asset);
            serialized.FindProperty("_lawId").stringValue = lawId;
            serialized.FindProperty("_displayName").stringValue = displayName;
            SerializedProperty weeklyCost = serialized.FindProperty("_weeklyHdlCost");
            weeklyCost.FindPropertyRelative("H").intValue = hCost;
            weeklyCost.FindPropertyRelative("D").intValue = dCost;
            weeklyCost.FindPropertyRelative("L").intValue = lCost;
            serialized.FindProperty("_ingressModifier").intValue = ingress;
            serialized.FindProperty("_spreadModifier").intValue = spread;
            serialized.FindProperty("_complianceModifier").intValue = compliance;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static void CreatePortEventCard(PortCardSpec spec)
        {
            string assetPath = $"{EventsPath}/{spec.CardId}.asset";
            EventCardDefinitionSO asset = LoadOrCreate<EventCardDefinitionSO>(assetPath);
            SerializedObject serialized = new SerializedObject(asset);
            serialized.FindProperty("_cardId").stringValue = spec.CardId;
            serialized.FindProperty("_chainId").stringValue = PortChainId;
            serialized.FindProperty("_isRoot").boolValue = spec.IsRoot;

            SerializedProperty choices = serialized.FindProperty("_choices");
            choices.arraySize = 2;
            SetChoice(choices.GetArrayElementAtIndex(0), spec.ChoiceA);
            SetChoice(choices.GetArrayElementAtIndex(1), spec.ChoiceB);

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static void SetChoice(SerializedProperty choiceProperty, ChoiceSpec spec)
        {
            choiceProperty.FindPropertyRelative("ChoiceId").stringValue = spec.ChoiceId;
            choiceProperty.FindPropertyRelative("Label").stringValue = spec.Label;
            choiceProperty.FindPropertyRelative("NextCardId").stringValue = spec.NextCardId;
            SerializedProperty effects = choiceProperty.FindPropertyRelative("Effects");
            effects.arraySize = 1;
            SerializedProperty effect = effects.GetArrayElementAtIndex(0);
            effect.FindPropertyRelative("EffectType").enumValueIndex = (int)spec.EffectType;
            effect.FindPropertyRelative("TargetProvinceId").stringValue = "PORT_HIGHEST_RISK";
            effect.FindPropertyRelative("Value").intValue = spec.EffectValue;
            SerializedProperty cost = effect.FindPropertyRelative("Cost");
            cost.FindPropertyRelative("H").intValue = spec.HCost;
            cost.FindPropertyRelative("D").intValue = spec.DCost;
            cost.FindPropertyRelative("L").intValue = spec.LCost;
        }

        private static void CreateProvince(
            string provinceId,
            string displayName,
            int[] populationByStrata,
            float urbanization,
            float density,
            float sanitation,
            float tradeExposure,
            float mobility,
            float compliance,
            int isolationBedsPer1k,
            int careCapacityPer1k,
            int burialCapacityPer1k,
            bool isPort,
            List<string> adjacentProvinceIds)
        {
            string assetPath = $"{ProvincesPath}/{provinceId}.asset";
            ProvinceDefinitionSO asset = LoadOrCreate<ProvinceDefinitionSO>(assetPath);
            SerializedObject serialized = new SerializedObject(asset);
            serialized.FindProperty("_provinceId").stringValue = provinceId;
            serialized.FindProperty("_displayName").stringValue = displayName;

            SerializedProperty population = serialized.FindProperty("_populationByStrata");
            population.arraySize = populationByStrata.Length;
            for (int i = 0; i < populationByStrata.Length; i++)
            {
                population.GetArrayElementAtIndex(i).intValue = populationByStrata[i];
            }

            serialized.FindProperty("_urbanization").floatValue = urbanization;
            serialized.FindProperty("_density").floatValue = density;
            serialized.FindProperty("_sanitation").floatValue = sanitation;
            serialized.FindProperty("_tradeExposure").floatValue = tradeExposure;
            serialized.FindProperty("_mobility").floatValue = mobility;
            serialized.FindProperty("_compliance").floatValue = compliance;
            serialized.FindProperty("_isolationBedsPer1k").intValue = isolationBedsPer1k;
            serialized.FindProperty("_careCapacityPer1k").intValue = careCapacityPer1k;
            serialized.FindProperty("_burialCapacityPer1k").intValue = burialCapacityPer1k;
            serialized.FindProperty("_isPort").boolValue = isPort;

            SerializedProperty adjacent = serialized.FindProperty("_adjacentProvinceIds");
            adjacent.arraySize = adjacentProvinceIds.Count;
            for (int i = 0; i < adjacentProvinceIds.Count; i++)
            {
                adjacent.GetArrayElementAtIndex(i).stringValue = adjacentProvinceIds[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static List<string> BuildAdjacentIds(int absoluteIndex)
        {
            int previous = absoluteIndex == 1 ? 20 : absoluteIndex - 1;
            int next = absoluteIndex == 20 ? 1 : absoluteIndex + 1;
            return new List<string> { ToProvinceId(previous), ToProvinceId(next) };
        }

        private static string ToProvinceId(int absoluteIndex)
        {
            return absoluteIndex <= 5
                ? $"P-PORT-{absoluteIndex:D2}"
                : $"P-INLAND-{(absoluteIndex - 5):D2}";
        }

        private static T LoadOrCreate<T>(string assetPath) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, assetPath);
            return asset;
        }

        private static void EnsureFolder(string parentPath, string folderName)
        {
            string fullPath = $"{parentPath}/{folderName}";
            if (AssetDatabase.IsValidFolder(fullPath))
            {
                return;
            }

            AssetDatabase.CreateFolder(parentPath, folderName);
        }

        private readonly struct PortCardSpec
        {
            public PortCardSpec(string cardId, bool isRoot, ChoiceSpec choiceA, ChoiceSpec choiceB)
            {
                CardId = cardId;
                IsRoot = isRoot;
                ChoiceA = choiceA;
                ChoiceB = choiceB;
            }

            public string CardId { get; }

            public bool IsRoot { get; }

            public ChoiceSpec ChoiceA { get; }

            public ChoiceSpec ChoiceB { get; }
        }

        private readonly struct ChoiceSpec
        {
            public ChoiceSpec(
                string choiceId,
                string label,
                string nextCardId,
                EventEffectType effectType,
                int effectValue,
                int hCost,
                int dCost,
                int lCost)
            {
                ChoiceId = choiceId;
                Label = label;
                NextCardId = nextCardId;
                EffectType = effectType;
                EffectValue = effectValue;
                HCost = hCost;
                DCost = dCost;
                LCost = lCost;
            }

            public string ChoiceId { get; }

            public string Label { get; }

            public string NextCardId { get; }

            public EventEffectType EffectType { get; }

            public int EffectValue { get; }

            public int HCost { get; }

            public int DCost { get; }

            public int LCost { get; }
        }
    }
}
