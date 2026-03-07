using System;
using System.Collections.Generic;

namespace PoxAndCrown.Runtime.UI
{
    public enum WeekControlActionCode
    {
        Success = 0,
        NotInitialized = 1,
        ChoicePending = 2,
        NoPendingChoice = 3,
        InvalidChoice = 4,
        UnknownLaw = 5,
        AlreadyActive = 6,
        InsufficientResources = 7,
        InvalidDefinition = 8
    }

    public readonly struct WeekControlActionResult
    {
        public WeekControlActionResult(bool succeeded, WeekControlActionCode code, string message)
        {
            Succeeded = succeeded;
            Code = code;
            Message = message ?? string.Empty;
        }

        public bool Succeeded { get; }

        public WeekControlActionCode Code { get; }

        public string Message { get; }
    }

    public readonly struct WeekAdvanceResult
    {
        public WeekAdvanceResult(bool succeeded, WeekControlActionCode code, string message, WeekOutcomeSummary summary)
        {
            Succeeded = succeeded;
            Code = code;
            Message = message ?? string.Empty;
            Summary = summary;
        }

        public bool Succeeded { get; }

        public WeekControlActionCode Code { get; }

        public string Message { get; }

        public WeekOutcomeSummary Summary { get; }
    }

    public sealed class WeekOutcomeSummary
    {
        public WeekOutcomeSummary(
            int weekBefore,
            int weekAfter,
            int hDelta,
            int dDelta,
            int lDelta,
            string pendingEventCardId,
            int completedChainCount,
            IReadOnlyList<string> phaseChangedProvinceIds,
            IReadOnlyList<string> topPressureIncreaseProvinceIds,
            IReadOnlyList<string> formattedLines)
        {
            WeekBefore = weekBefore;
            WeekAfter = weekAfter;
            HDelta = hDelta;
            DDelta = dDelta;
            LDelta = lDelta;
            PendingEventCardId = pendingEventCardId ?? string.Empty;
            CompletedChainCount = completedChainCount;
            PhaseChangedProvinceIds = phaseChangedProvinceIds ?? Array.Empty<string>();
            TopPressureIncreaseProvinceIds = topPressureIncreaseProvinceIds ?? Array.Empty<string>();
            FormattedLines = formattedLines ?? Array.Empty<string>();
        }

        public int WeekBefore { get; }

        public int WeekAfter { get; }

        public int HDelta { get; }

        public int DDelta { get; }

        public int LDelta { get; }

        public string PendingEventCardId { get; }

        public int CompletedChainCount { get; }

        public IReadOnlyList<string> PhaseChangedProvinceIds { get; }

        public IReadOnlyList<string> TopPressureIncreaseProvinceIds { get; }

        public IReadOnlyList<string> FormattedLines { get; }
    }
}
