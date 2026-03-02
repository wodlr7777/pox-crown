using System.Collections;
using NUnit.Framework;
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
    }
}
