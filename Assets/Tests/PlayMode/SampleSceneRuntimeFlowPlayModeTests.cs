using System.Collections;
using NUnit.Framework;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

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
            Assert.Greater(bootstrapper.WeekControlPanel.AvailableLaws.Count, 0);

            var law = bootstrapper.WeekControlPanel.AvailableLaws[0];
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

            int hBeforeWeek = state.Hdl.H;
            int dBeforeWeek = state.Hdl.D;
            int lBeforeWeek = state.Hdl.L;

            Assert.IsTrue(bootstrapper.WeekControlPanel.NextWeek());

            Assert.AreEqual(hBeforeWeek - law.WeeklyHdlCost.H, state.Hdl.H);
            Assert.AreEqual(dBeforeWeek - law.WeeklyHdlCost.D, state.Hdl.D);
            Assert.AreEqual(lBeforeWeek - law.WeeklyHdlCost.L, state.Hdl.L);
        }
    }
}
