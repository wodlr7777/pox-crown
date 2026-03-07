using System.Collections;
using System.Reflection;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using PoxAndCrown.Runtime.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace PoxAndCrown.Tests.PlayMode
{
    public class SampleSceneRuntimeFlowPlayModeTests
    {
        [UnityTest]
        public IEnumerator SampleScene_WhenLoaded_CanAdvanceWeekAndResolveEvent()
        {
            yield return SceneManager.LoadSceneAsync("SampleScene", LoadSceneMode.Single);
            yield return null;

            RuntimeSceneBootstrapper bootstrapper = Object.FindFirstObjectByType<RuntimeSceneBootstrapper>();
            Assert.IsNotNull(bootstrapper);
            Assert.IsNotNull(bootstrapper.WeekControlPanel);
            Assert.IsTrue(bootstrapper.WeekControlPanel.IsInitialized);
            Assert.GreaterOrEqual(bootstrapper.WeekControlPanel.CurrentState.Provinces.Count, 1);

            int weekBefore = bootstrapper.WeekControlPanel.CurrentState.Week;
            Assert.IsTrue(bootstrapper.WeekControlPanel.NextWeek());

            if (bootstrapper.WeekControlPanel.CurrentState.EventState.IsAwaitingChoice)
            {
                string choiceId = bootstrapper.WeekControlPanel.CurrentState.EventState.PendingChoices[0].ChoiceId;
                Assert.IsTrue(bootstrapper.WeekControlPanel.SelectEventChoice(choiceId));
            }

            Assert.GreaterOrEqual(bootstrapper.WeekControlPanel.CurrentState.Week, weekBefore + 1);
        }

        [UnityTest]
        public IEnumerator SampleScene_ModeAndSelectionChange_UpdatesTooltipTarget()
        {
            yield return SceneManager.LoadSceneAsync("SampleScene", LoadSceneMode.Single);
            yield return null;

            RuntimeSceneBootstrapper bootstrapper = Object.FindFirstObjectByType<RuntimeSceneBootstrapper>();
            Assert.IsNotNull(bootstrapper);
            Assert.IsNotNull(bootstrapper.MapModeController);
            Assert.IsNotNull(bootstrapper.MapView);
            Assert.IsNotNull(bootstrapper.HudPresenter);

            ProvinceState selectedCandidate = null;
            for (int i = bootstrapper.WeekControlPanel.CurrentState.Provinces.Count - 1; i >= 0; i--)
            {
                ProvinceState candidate = bootstrapper.WeekControlPanel.CurrentState.Provinces[i];
                if (candidate != null && !string.IsNullOrWhiteSpace(candidate.ProvinceId))
                {
                    selectedCandidate = candidate;
                    break;
                }
            }

            Assert.IsNotNull(selectedCandidate);
            bootstrapper.MapModeController.SetEconomicImpactMode();
            Assert.IsTrue(bootstrapper.MapView.TrySelectProvince(selectedCandidate.ProvinceId));

            bootstrapper.HudPresenter.RefreshForTests();
            yield return null;

            Assert.AreEqual(MapMode.EconomicImpact, bootstrapper.MapModeController.CurrentMode);
            Assert.AreEqual(selectedCandidate.ProvinceId, bootstrapper.HudPresenter.CurrentTooltipProvinceId);
            Assert.That(bootstrapper.HudPresenter.CurrentTooltipText, Does.Contain(selectedCandidate.ProvinceId));
            Assert.That(bootstrapper.HudPresenter.CurrentTooltipText, Does.Contain("질병 단계:"));
            Assert.That(bootstrapper.HudPresenter.CurrentTooltipText, Does.Contain("격리/치료/매장 수용력:"));
            Assert.That(bootstrapper.HudPresenter.CurrentTooltipText, Does.Contain("위험 기여도 총합:"));
        }

        [UnityTest]
        public IEnumerator SampleScene_ActivateLaw_UpdatesHdlAndHud()
        {
            yield return SceneManager.LoadSceneAsync("SampleScene", LoadSceneMode.Single);
            yield return null;

            RuntimeSceneBootstrapper bootstrapper = Object.FindFirstObjectByType<RuntimeSceneBootstrapper>();
            Assert.IsNotNull(bootstrapper);
            Assert.IsNotNull(bootstrapper.WeekControlPanel);
            Assert.IsNotNull(bootstrapper.HudPresenter);
            Assert.AreEqual(12, bootstrapper.WeekControlPanel.AvailableLaws.Count);

            LawDefinitionSO law = bootstrapper.WeekControlPanel.AvailableLaws[0];
            GameState state = bootstrapper.WeekControlPanel.CurrentState;
            int hBeforeActivation = state.Hdl.H;
            int dBeforeActivation = state.Hdl.D;
            int lBeforeActivation = state.Hdl.L;

            Assert.IsTrue(bootstrapper.WeekControlPanel.ActivateLaw(law.LawId));
            bootstrapper.HudPresenter.RefreshForTests();
            yield return null;

            Assert.AreEqual(hBeforeActivation - law.WeeklyHdlCost.H, state.Hdl.H);
            Assert.AreEqual(dBeforeActivation - law.WeeklyHdlCost.D, state.Hdl.D);
            Assert.AreEqual(lBeforeActivation - law.WeeklyHdlCost.L, state.Hdl.L);
            Assert.That(bootstrapper.HudPresenter.CurrentActiveLawsText, Does.Contain(law.DisplayName));
            Assert.That(ReadHudText(bootstrapper.HudPresenter, "CurrentActionFeedbackText"), Does.Contain("집행"));
            Assert.That(ReadHudText(bootstrapper.HudPresenter, "CurrentActionFeedbackText"), Does.Contain(law.DisplayName));

            int hBeforeWeek = state.Hdl.H;
            int dBeforeWeek = state.Hdl.D;
            int lBeforeWeek = state.Hdl.L;

            Assert.IsTrue(bootstrapper.WeekControlPanel.NextWeek());
            bootstrapper.HudPresenter.RefreshForTests();
            yield return null;

            Assert.AreEqual(hBeforeWeek - law.WeeklyHdlCost.H, state.Hdl.H);
            Assert.AreEqual(dBeforeWeek - law.WeeklyHdlCost.D, state.Hdl.D);
            Assert.AreEqual(lBeforeWeek - law.WeeklyHdlCost.L, state.Hdl.L);
            Assert.That(ReadHudText(bootstrapper.HudPresenter, "CurrentWeekOutcomeText"), Does.Contain("주간 요약"));
        }

        [UnityTest]
        public IEnumerator SampleScene_HudCanCycleToLastLaw_AndActivateIt()
        {
            yield return SceneManager.LoadSceneAsync("SampleScene", LoadSceneMode.Single);
            yield return null;

            RuntimeSceneBootstrapper bootstrapper = Object.FindFirstObjectByType<RuntimeSceneBootstrapper>();
            Assert.IsNotNull(bootstrapper);
            Assert.IsNotNull(bootstrapper.WeekControlPanel);
            Assert.IsNotNull(bootstrapper.HudPresenter);
            Assert.AreEqual(12, bootstrapper.WeekControlPanel.AvailableLaws.Count);

            LawDefinitionSO law = bootstrapper.WeekControlPanel.AvailableLaws[bootstrapper.WeekControlPanel.AvailableLaws.Count - 1];
            GameState state = bootstrapper.WeekControlPanel.CurrentState;
            int hBefore = state.Hdl.H;
            int dBefore = state.Hdl.D;
            int lBefore = state.Hdl.L;

            for (int i = 0; i < bootstrapper.WeekControlPanel.AvailableLaws.Count - 1; i++)
            {
                InvokeHudButton(bootstrapper.HudPresenter, "_nextLawButton");
            }

            bootstrapper.HudPresenter.RefreshForTests();
            yield return null;

            Assert.That(bootstrapper.HudPresenter.CurrentLawSelectionText, Does.Contain(law.DisplayName));

            InvokeHudButton(bootstrapper.HudPresenter, "_activateLawButton");
            bootstrapper.HudPresenter.RefreshForTests();
            yield return null;

            Assert.AreEqual(hBefore - law.WeeklyHdlCost.H, state.Hdl.H);
            Assert.AreEqual(dBefore - law.WeeklyHdlCost.D, state.Hdl.D);
            Assert.AreEqual(lBefore - law.WeeklyHdlCost.L, state.Hdl.L);
            Assert.That(bootstrapper.HudPresenter.CurrentActiveLawsText, Does.Contain(law.DisplayName));
            Assert.That(ReadHudText(bootstrapper.HudPresenter, "CurrentActionFeedbackText"), Does.Contain(law.DisplayName));
        }

        [UnityTest]
        public IEnumerator SampleScene_NextWeekFeedback_UpdatesEventStatusAndSummary()
        {
            yield return SceneManager.LoadSceneAsync("SampleScene", LoadSceneMode.Single);
            yield return null;

            RuntimeSceneBootstrapper bootstrapper = Object.FindFirstObjectByType<RuntimeSceneBootstrapper>();
            Assert.IsNotNull(bootstrapper);
            Assert.IsNotNull(bootstrapper.WeekControlPanel);
            Assert.IsNotNull(bootstrapper.HudPresenter);

            GameState state = bootstrapper.WeekControlPanel.CurrentState;
            ProvinceState selectedPort = null;
            for (int i = 0; i < state.Provinces.Count; i++)
            {
                if (!state.Provinces[i].IsPort)
                {
                    continue;
                }

                selectedPort = state.Provinces[i];
                break;
            }

            Assert.IsNotNull(selectedPort);
            selectedPort.Phase = DiseasePhase.Outbreak;
            selectedPort.InfectionPressure = 60;

            Assert.IsTrue(bootstrapper.WeekControlPanel.NextWeek());
            bootstrapper.HudPresenter.RefreshForTests();
            yield return null;

            Assert.That(ReadHudText(bootstrapper.HudPresenter, "CurrentEventStatusText"), Does.Contain("선택 필요"));
            Assert.That(ReadHudText(bootstrapper.HudPresenter, "CurrentWeekOutcomeText"), Does.Contain("대기 이벤트"));
        }

        [UnityTest]
        public IEnumerator SampleScene_PortChain_BChoice_TransitionsToConfiguredNextCard()
        {
            yield return SceneManager.LoadSceneAsync("SampleScene", LoadSceneMode.Single);
            yield return null;

            RuntimeSceneBootstrapper bootstrapper = Object.FindFirstObjectByType<RuntimeSceneBootstrapper>();
            Assert.IsNotNull(bootstrapper);
            Assert.IsNotNull(bootstrapper.WeekControlPanel);
            Assert.IsTrue(bootstrapper.WeekControlPanel.IsInitialized);
            Assert.Greater(bootstrapper.EventCards.Count, 0);
            Assert.IsNotNull(bootstrapper.HudPresenter);

            GameState state = bootstrapper.WeekControlPanel.CurrentState;
            ProvinceState selectedPort = null;
            for (int i = 0; i < state.Provinces.Count; i++)
            {
                if (!state.Provinces[i].IsPort)
                {
                    continue;
                }

                selectedPort = state.Provinces[i];
                break;
            }

            Assert.IsNotNull(selectedPort);
            selectedPort.Phase = DiseasePhase.Outbreak;
            selectedPort.InfectionPressure = 60;

            Assert.IsTrue(bootstrapper.WeekControlPanel.NextWeek());
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.AreEqual("PORT_CHAIN_A_CARD_01", state.EventState.PendingCardId);

            EventCardDefinitionSO pendingCard = FindCardById(bootstrapper.EventCards, state.EventState.PendingCardId);
            Assert.IsNotNull(pendingCard);

            EventChoiceDefinition bChoice = FindChoiceById(pendingCard, "B");
            Assert.IsNotNull(bChoice);
            Assert.IsFalse(string.IsNullOrWhiteSpace(bChoice.NextCardId));

            Assert.IsTrue(bootstrapper.WeekControlPanel.SelectEventChoice("B"));
            bootstrapper.HudPresenter.RefreshForTests();
            yield return null;

            Assert.IsFalse(state.EventState.IsAwaitingChoice);
            Assert.AreEqual(bChoice.NextCardId, state.EventState.ActiveCardId);
            Assert.That(ReadHudText(bootstrapper.HudPresenter, "CurrentEventStatusText"), Does.Contain("대기 없음"));
            Assert.That(ReadHudText(bootstrapper.HudPresenter, "CurrentWeekOutcomeText"), Does.Contain("대기 이벤트: 없음"));

            Assert.IsTrue(bootstrapper.WeekControlPanel.NextWeek());
            Assert.IsTrue(state.EventState.IsAwaitingChoice);
            Assert.AreEqual(bChoice.NextCardId, state.EventState.PendingCardId);
        }

        private static EventCardDefinitionSO FindCardById(System.Collections.Generic.IReadOnlyList<EventCardDefinitionSO> cards, string cardId)
        {
            for (int i = 0; i < cards.Count; i++)
            {
                EventCardDefinitionSO card = cards[i];
                if (card != null && string.Equals(card.CardId, cardId, System.StringComparison.Ordinal))
                {
                    return card;
                }
            }

            return null;
        }

        private static EventChoiceDefinition FindChoiceById(EventCardDefinitionSO card, string choiceId)
        {
            for (int i = 0; i < card.Choices.Count; i++)
            {
                EventChoiceDefinition choice = card.Choices[i];
                if (string.Equals(choice.ChoiceId, choiceId, System.StringComparison.Ordinal))
                {
                    return choice;
                }
            }

            return null;
        }

        private static string ReadHudText(RuntimeHudPresenter presenter, string propertyName)
        {
            PropertyInfo property = presenter.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
            Assert.IsNotNull(property, $"{propertyName} 공개 프로퍼티가 필요합니다.");
            return property.GetValue(presenter) as string ?? string.Empty;
        }

        private static void InvokeHudButton(RuntimeHudPresenter presenter, string fieldName)
        {
            FieldInfo field = presenter.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"{fieldName} 비공개 필드가 필요합니다.");
            Button button = field.GetValue(presenter) as Button;
            Assert.IsNotNull(button, $"{fieldName} 버튼 참조가 필요합니다.");
            button.onClick.Invoke();
        }
    }
}
