using System;
using System.Collections.Generic;
using System.Text;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Simulation;

namespace PoxAndCrown.Tests.EditMode
{
    public static class DeterministicReplayRunner
    {
        public static string RunDigest(
            Func<GameState> createState,
            Func<WeeklyTickPipeline> createPipeline,
            IReadOnlyList<int> seeds,
            IReadOnlyList<string> choiceSequence)
        {
            if (createState == null)
            {
                throw new ArgumentNullException(nameof(createState));
            }

            if (createPipeline == null)
            {
                throw new ArgumentNullException(nameof(createPipeline));
            }

            if (seeds == null)
            {
                throw new ArgumentNullException(nameof(seeds));
            }

            GameState state = createState();
            WeeklyTickPipeline pipeline = createPipeline();
            int choiceCursor = 0;
            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < seeds.Count; i++)
            {
                pipeline.Tick(state, seeds[i]);
                ResolvePendingChoices(pipeline, state, choiceSequence, ref choiceCursor);
                builder.AppendLine(DeterministicStateSnapshot.Serialize(state));
            }

            return builder.ToString();
        }

        private static void ResolvePendingChoices(
            WeeklyTickPipeline pipeline,
            GameState state,
            IReadOnlyList<string> choiceSequence,
            ref int choiceCursor)
        {
            while (state.EventState.IsAwaitingChoice)
            {
                string choiceId = GetChoiceId(state, choiceSequence, choiceCursor);
                bool resolved = pipeline.ResolvePendingEventChoice(state, choiceId);
                if (!resolved)
                {
                    throw new InvalidOperationException($"이벤트 선택 해소에 실패했습니다. choiceId={choiceId}");
                }

                choiceCursor += 1;
            }
        }

        private static string GetChoiceId(GameState state, IReadOnlyList<string> choiceSequence, int choiceCursor)
        {
            if (choiceSequence != null && choiceCursor < choiceSequence.Count)
            {
                return choiceSequence[choiceCursor];
            }

            if (state.EventState.PendingChoices.Count == 0)
            {
                throw new InvalidOperationException("이벤트 선택지가 비어 있습니다.");
            }

            return state.EventState.PendingChoices[0].ChoiceId;
        }
    }
}
