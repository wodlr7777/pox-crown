using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.Simulation;
using PoxAndCrown.Runtime.UI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PoxAndCrown.Tests.EditMode
{
    public class WeekControlPanelDetailedFeedbackTests
    {
        [Test]
        public void TryActivateLawDetailed_NotInitialized_ReturnsNotInitializedCodeAndMessage()
        {
            GameObject root = new GameObject("WeekControlPanelDetailedFeedbackTests_NotInitialized");
            WeekControlPanel panel = root.AddComponent<WeekControlPanel>();

            object result = InvokeDetailed(panel, "TryActivateLawDetailed", "LAW_PORT_QUARANTINE");

            AssertResult(result, false, "NotInitialized", "초기화");
            Object.DestroyImmediate(root);
        }

        [Test]
        public void TryActivateLawDetailed_UnknownLaw_ReturnsUnknownLawCodeAndMessage()
        {
            LawDefinitionSO[] laws =
            {
                LawDefinitionSO.CreateForTests("LAW_A", "법안 A", new ResourceCost(1, 0, 0), -2, -1, 0)
            };
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel(
                "WeekControlPanelDetailedFeedbackTests_UnknownLaw",
                10,
                10,
                10,
                laws);

            object result = InvokeDetailed(panel, "TryActivateLawDetailed", "LAW_UNKNOWN");

            AssertResult(result, false, "UnknownLaw", "법안");
            Assert.AreEqual(0, state.LawState.ActiveLaws.Count);
            Cleanup(root, laws);
        }

        [Test]
        public void TrySelectEventChoiceDetailed_NoPendingChoice_ReturnsNoPendingChoiceCodeAndMessage()
        {
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedPanel(
                "WeekControlPanelDetailedFeedbackTests_NoPendingChoice",
                20,
                20,
                20,
                Array.Empty<LawDefinitionSO>());

            Assert.IsFalse(state.EventState.IsAwaitingChoice);
            object result = InvokeDetailed(panel, "TrySelectEventChoiceDetailed", "A");

            AssertResult(result, false, "NoPendingChoice", "선택");
            Cleanup(root, Array.Empty<LawDefinitionSO>());
        }

        [Test]
        public void TrySelectEventChoiceDetailed_InsufficientResources_ReturnsInsufficientResourcesCodeAndMessage()
        {
            EventCardDefinitionSO[] cards =
            {
                CreateEventCardForTests("PORT_CHAIN_A", "PORT_CHAIN_A_CARD_RESOURCE", true, string.Empty, new ResourceCost(25, 0, 0))
            };
            (GameObject root, WeekControlPanel panel, GameState state, EventCardDefinitionSO[] generatedCards) = CreateInitializedCustomEventPanel(
                "WeekControlPanelDetailedFeedbackTests_ChoiceInsufficientResources",
                5,
                20,
                20,
                cards);

            Assert.IsTrue(panel.NextWeek());
            Assert.IsTrue(state.EventState.IsAwaitingChoice);

            WeekControlActionResult result = panel.TrySelectEventChoiceDetailed("A");

            Assert.IsFalse(result.Succeeded);
            Assert.AreEqual(WeekControlActionCode.InsufficientResources, result.Code);
            Assert.That(result.Message, Does.Contain("자원"));
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Cleanup(root, Array.Empty<LawDefinitionSO>(), generatedCards);
        }

        [Test]
        public void TrySelectEventChoiceDetailed_Success_RefreshesLastWeekOutcomeSummaryPendingEventState()
        {
            (GameObject root, WeekControlPanel panel, GameState state, EventCardDefinitionSO[] cards) = CreateInitializedLinearEventPanel(
                "WeekControlPanelDetailedFeedbackTests_ChoiceSummarySync");

            Assert.IsTrue(panel.NextWeek());
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.That(panel.LastWeekOutcomeSummary.FormattedLines[2], Does.Contain("대기 이벤트:"));
            Assert.That(panel.LastWeekOutcomeSummary.FormattedLines[2], Does.Not.Contain("없음"));

            WeekControlActionResult result = panel.TrySelectEventChoiceDetailed("A");

            Assert.IsTrue(result.Succeeded);
            Assert.IsFalse(state.EventState.IsAwaitingChoice);
            Assert.IsNotNull(panel.LastWeekOutcomeSummary);
            Assert.AreEqual(string.Empty, panel.LastWeekOutcomeSummary.PendingEventCardId);
            Assert.That(panel.LastWeekOutcomeSummary.FormattedLines[2], Does.Contain("대기 이벤트: 없음"));
            Cleanup(root, Array.Empty<LawDefinitionSO>(), cards);
        }

        [Test]
        public void TryNextWeekDetailed_Success_ReturnsSummaryWithConfiguredFields()
        {
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedEventPanel(
                "WeekControlPanelDetailedFeedbackTests_NextWeekSummary");

            int weekBefore = state.Week;
            object result = InvokeDetailed(panel, "TryNextWeekDetailed");

            AssertResult(result, true, "Success", "다음 주");

            object summary = GetPropertyValue(result, "Summary");
            Assert.IsNotNull(summary);
            Assert.AreEqual(weekBefore, GetPropertyValue(summary, "WeekBefore"));
            Assert.AreEqual(weekBefore + 1, GetPropertyValue(summary, "WeekAfter"));
            Assert.IsNotNull(GetPropertyValue(summary, "PendingEventCardId"));
            Assert.IsNotNull(GetPropertyValue(summary, "PhaseChangedProvinceIds"));
            Assert.IsNotNull(GetPropertyValue(summary, "TopPressureIncreaseProvinceIds"));
            Assert.IsNotNull(GetPropertyValue(summary, "FormattedLines"));
            Cleanup(root, Array.Empty<LawDefinitionSO>());
        }

        [Test]
        public void TryNextWeekDetailed_Success_StoresLastActionResultAndWeekOutcomeSummary()
        {
            (GameObject root, WeekControlPanel panel, GameState state) = CreateInitializedEventPanel(
                "WeekControlPanelDetailedFeedbackTests_LastFeedback");

            object result = InvokeDetailed(panel, "TryNextWeekDetailed");
            object lastActionResult = GetPropertyValue(panel, "LastActionResult");
            object lastWeekOutcomeSummary = GetPropertyValue(panel, "LastWeekOutcomeSummary");

            Assert.AreEqual(GetPropertyValue(result, "Message"), GetPropertyValue(lastActionResult, "Message"));
            Assert.IsNotNull(lastWeekOutcomeSummary);
            Assert.AreEqual(state.Week, GetPropertyValue(lastWeekOutcomeSummary, "WeekAfter"));
            Cleanup(root, Array.Empty<LawDefinitionSO>());
        }

        private static object InvokeDetailed(object target, string methodName, params object[] args)
        {
            MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public);
            Assert.IsNotNull(method, $"{methodName} 공개 메서드가 필요합니다.");
            return method.Invoke(target, args);
        }

        private static object GetPropertyValue(object target, string propertyName)
        {
            PropertyInfo property = target.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
            Assert.IsNotNull(property, $"{target.GetType().Name}.{propertyName} 공개 프로퍼티가 필요합니다.");
            return property.GetValue(target);
        }

        private static void AssertResult(
            object result,
            bool expectedSucceeded,
            string expectedCode,
            string expectedMessageFragment)
        {
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedSucceeded, GetPropertyValue(result, "Succeeded"));
            Assert.AreEqual(expectedCode, GetPropertyValue(result, "Code").ToString());
            Assert.That(GetPropertyValue(result, "Message").ToString(), Does.Contain(expectedMessageFragment));
        }

        private static (GameObject root, WeekControlPanel panel, GameState state) CreateInitializedPanel(
            string rootName,
            int h,
            int d,
            int l,
            IReadOnlyList<LawDefinitionSO> laws)
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                DisplayName = "항만 주 1",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 45,
                Compliance = 55f
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(h, d, l));
            EventEngine engine = EventEngine.CreateForTests(Array.Empty<EventCardDefinitionSO>());
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            GameObject root = new GameObject(rootName);
            WeekControlPanel panel = root.AddComponent<WeekControlPanel>();
            panel.Initialize(pipeline, state, laws);
            return (root, panel, state);
        }

        private static (GameObject root, WeekControlPanel panel, GameState state) CreateInitializedEventPanel(string rootName)
        {
            ProvinceState portProvince = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                DisplayName = "항만 주 1",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 60,
                TradeExposure = 55f,
                Mobility = 50f,
                Density = 50f,
                Compliance = 45f,
                Sanitation = 30f,
                IsolationBedsPer1k = 3,
                CareCapacityPer1k = 4,
                BurialCapacityPer1k = 2
            };
            ProvinceState inlandProvince = new ProvinceState
            {
                ProvinceId = "P-INLAND-01",
                DisplayName = "내륙 주 1",
                IsPort = false,
                Phase = DiseasePhase.Suspected,
                InfectionPressure = 20,
                TradeExposure = 20f,
                Mobility = 25f,
                Density = 35f,
                Compliance = 65f,
                Sanitation = 45f,
                IsolationBedsPer1k = 2,
                CareCapacityPer1k = 3,
                BurialCapacityPer1k = 2
            };

            GameState state = new GameState(
                new List<ProvinceState> { portProvince, inlandProvince },
                new HdlLedger(20, 20, 20));
            EventEngine engine = EventEngine.CreateForTests(EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2));
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            GameObject root = new GameObject(rootName);
            WeekControlPanel panel = root.AddComponent<WeekControlPanel>();
            panel.Initialize(pipeline, state, Array.Empty<LawDefinitionSO>());
            return (root, panel, state);
        }

        private static (GameObject root, WeekControlPanel panel, GameState state, EventCardDefinitionSO[] cards) CreateInitializedLinearEventPanel(string rootName)
        {
            EventCardDefinitionSO[] cards = EventCardDefinitionSO.CreateLinearChainForTests("PORT_CHAIN_A", 2).ToArray();
            return CreateInitializedCustomEventPanel(rootName, 20, 20, 20, cards);
        }

        private static (GameObject root, WeekControlPanel panel, GameState state, EventCardDefinitionSO[] cards) CreateInitializedCustomEventPanel(
            string rootName,
            int h,
            int d,
            int l,
            IReadOnlyList<EventCardDefinitionSO> cards)
        {
            ProvinceState province = new ProvinceState
            {
                ProvinceId = "P-PORT-01",
                DisplayName = "항만 주 1",
                IsPort = true,
                Phase = DiseasePhase.Outbreak,
                InfectionPressure = 60,
                TradeExposure = 55f,
                Mobility = 50f,
                Density = 50f,
                Compliance = 45f,
                Sanitation = 30f,
                IsolationBedsPer1k = 3,
                CareCapacityPer1k = 4,
                BurialCapacityPer1k = 2
            };

            GameState state = new GameState(new List<ProvinceState> { province }, new HdlLedger(h, d, l));
            EventEngine engine = EventEngine.CreateForTests(cards);
            WeeklyTickPipeline pipeline = WeeklyTickPipeline.CreateDefault(engine);

            GameObject root = new GameObject(rootName);
            WeekControlPanel panel = root.AddComponent<WeekControlPanel>();
            panel.Initialize(pipeline, state, Array.Empty<LawDefinitionSO>());

            EventCardDefinitionSO[] cardArray = new EventCardDefinitionSO[cards.Count];
            for (int i = 0; i < cards.Count; i++)
            {
                cardArray[i] = cards[i];
            }

            return (root, panel, state, cardArray);
        }

        private static EventCardDefinitionSO CreateEventCardForTests(
            string chainId,
            string cardId,
            bool isRoot,
            string nextCardId,
            ResourceCost cost)
        {
            EventCardDefinitionSO card = ScriptableObject.CreateInstance<EventCardDefinitionSO>();
            SetPrivateField(card, "_chainId", chainId);
            SetPrivateField(card, "_cardId", cardId);
            SetPrivateField(card, "_isRoot", isRoot);
            SetPrivateField(card, "_choices", new List<EventChoiceDefinition>
            {
                new EventChoiceDefinition(
                    "A",
                    "강경 대응",
                    nextCardId,
                    new List<EventEffectDefinition>
                    {
                        new EventEffectDefinition(EventEffectType.AdjustInfectionPressure, "P-PORT-01", -4, cost)
                    })
            });
            return card;
        }

        private static void SetPrivateField<T>(object target, string fieldName, T value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"{target.GetType().Name}.{fieldName} 비공개 필드가 필요합니다.");
            field.SetValue(target, value);
        }

        private static void Cleanup(GameObject root, IReadOnlyList<LawDefinitionSO> laws, IReadOnlyList<EventCardDefinitionSO> cards = null)
        {
            Object.DestroyImmediate(root);
            if (laws != null)
            {
                for (int i = 0; i < laws.Count; i++)
                {
                    Object.DestroyImmediate(laws[i]);
                }
            }

            if (cards == null)
            {
                return;
            }

            for (int i = 0; i < cards.Count; i++)
            {
                Object.DestroyImmediate(cards[i]);
            }
        }
    }
}
