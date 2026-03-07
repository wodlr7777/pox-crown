using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.UI;
using UnityEditor;
using UnityEngine;

namespace PoxAndCrown.Tests.EditMode
{
    public class RuntimeSceneBootstrapperTests
    {
        [Test]
        public void InitializeRuntime_WhenDefinitionsProvided_InitializesStateAndBindings()
        {
            ProvinceDefinitionSO firstProvince = CreateProvinceDefinition("P-PORT-01", "항만 주 1", true, 55f, 45f, 3, 4, 2);
            ProvinceDefinitionSO secondProvince = CreateProvinceDefinition("P-INLAND-01", "내륙 주 1", false, 30f, 35f, 2, 2, 2);
            LawDefinitionSO[] laws =
            {
                LawDefinitionSO.CreateForTests("LAW_TEST", "테스트 법안", new ResourceCost(1, 0, 0), -1, -1, 1)
            };
            EventCardDefinitionSO[] cards = EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2).ToArray();

            GameObject runtimeRoot = new GameObject("RuntimeRoot_EditModeTest");
            RuntimeSceneBootstrapper bootstrapper = runtimeRoot.AddComponent<RuntimeSceneBootstrapper>();
            bootstrapper.SetDataForTests(new[] { firstProvince, secondProvince }, laws, cards);

            bootstrapper.InitializeRuntime();

            Assert.IsNotNull(bootstrapper.WeekControlPanel);
            Assert.IsTrue(bootstrapper.WeekControlPanel.IsInitialized);
            Assert.IsNotNull(bootstrapper.WeekControlPanel.CurrentState);
            Assert.AreEqual(2, bootstrapper.WeekControlPanel.CurrentState.Provinces.Count);
            Assert.AreEqual(1, bootstrapper.WeekControlPanel.AvailableLaws.Count);
            Assert.AreEqual("LAW_TEST", bootstrapper.WeekControlPanel.AvailableLaws[0].LawId);
            Assert.AreEqual(2, bootstrapper.MapView.BinderCount);

            Object.DestroyImmediate(runtimeRoot);
            Object.DestroyImmediate(firstProvince);
            Object.DestroyImmediate(secondProvince);
            Object.DestroyImmediate(laws[0]);
            for (int i = 0; i < cards.Length; i++)
            {
                Object.DestroyImmediate(cards[i]);
            }
        }

        [Test]
        public void InitializeRuntime_WhenUsingProjectData_LoadsTwelveLawDefinitions()
        {
            GameObject runtimeRoot = new GameObject("RuntimeRoot_ProjectDataLaws");
            RuntimeSceneBootstrapper bootstrapper = runtimeRoot.AddComponent<RuntimeSceneBootstrapper>();

            bootstrapper.InitializeRuntime();

            Assert.IsNotNull(bootstrapper.WeekControlPanel);
            Assert.IsTrue(bootstrapper.WeekControlPanel.IsInitialized);
            Assert.AreEqual(12, bootstrapper.WeekControlPanel.AvailableLaws.Count);

            Object.DestroyImmediate(runtimeRoot);
        }

        [Test]
        public void InitializeRuntime_WhenHudPresenterMissing_InstantiatesPrefabBackedPresenter()
        {
            ProvinceDefinitionSO province = CreateProvinceDefinition("P-PORT-01", "항만 주 1", true, 55f, 45f, 3, 4, 2);
            LawDefinitionSO[] laws =
            {
                LawDefinitionSO.CreateForTests("LAW_TEST", "테스트 법안", new ResourceCost(1, 0, 0), -1, -1, 1)
            };
            EventCardDefinitionSO[] cards = EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2).ToArray();

            GameObject runtimeRoot = new GameObject("RuntimeRoot_PrefabHud");
            RuntimeSceneBootstrapper bootstrapper = runtimeRoot.AddComponent<RuntimeSceneBootstrapper>();
            bootstrapper.SetDataForTests(new[] { province }, laws, cards);

            bootstrapper.InitializeRuntime();

            Assert.IsNotNull(bootstrapper.HudPresenter);
            Assert.AreEqual("RuntimeHudRoot", bootstrapper.HudPresenter.gameObject.name);
            Assert.IsFalse(GetPrivateField<bool>(bootstrapper.HudPresenter, "_autoBuildUi"));

            Object.DestroyImmediate(runtimeRoot);
            Object.DestroyImmediate(province);
            Object.DestroyImmediate(laws[0]);
            for (int i = 0; i < cards.Length; i++)
            {
                Object.DestroyImmediate(cards[i]);
            }
        }

        private static T GetPrivateField<T>(object target, string fieldName)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"{target.GetType().Name}.{fieldName} 비공개 필드가 필요합니다.");
            return (T)field.GetValue(target);
        }

        private static ProvinceDefinitionSO CreateProvinceDefinition(
            string provinceId,
            string displayName,
            bool isPort,
            float density,
            float tradeExposure,
            int isolationBedsPer1k,
            int careCapacityPer1k,
            int burialCapacityPer1k)
        {
            ProvinceDefinitionSO asset = ScriptableObject.CreateInstance<ProvinceDefinitionSO>();
            SerializedObject serialized = new SerializedObject(asset);

            serialized.FindProperty("_provinceId").stringValue = provinceId;
            serialized.FindProperty("_displayName").stringValue = displayName;
            SerializedProperty population = serialized.FindProperty("_populationByStrata");
            population.arraySize = 4;
            population.GetArrayElementAtIndex(0).intValue = 5000;
            population.GetArrayElementAtIndex(1).intValue = 3000;
            population.GetArrayElementAtIndex(2).intValue = 2000;
            population.GetArrayElementAtIndex(3).intValue = 1000;

            serialized.FindProperty("_urbanization").floatValue = isPort ? 60f : 40f;
            serialized.FindProperty("_density").floatValue = density;
            serialized.FindProperty("_sanitation").floatValue = 35f;
            serialized.FindProperty("_tradeExposure").floatValue = tradeExposure;
            serialized.FindProperty("_mobility").floatValue = isPort ? 55f : 30f;
            serialized.FindProperty("_compliance").floatValue = 50f;
            serialized.FindProperty("_isolationBedsPer1k").intValue = isolationBedsPer1k;
            serialized.FindProperty("_careCapacityPer1k").intValue = careCapacityPer1k;
            serialized.FindProperty("_burialCapacityPer1k").intValue = burialCapacityPer1k;
            serialized.FindProperty("_isPort").boolValue = isPort;

            SerializedProperty adjacent = serialized.FindProperty("_adjacentProvinceIds");
            adjacent.arraySize = 0;

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }
    }
}
