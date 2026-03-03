using System;
using System.Globalization;
using System.Text;
using PoxAndCrown.Runtime.Domain;

namespace PoxAndCrown.Tests.EditMode
{
    public static class DeterministicStateSnapshot
    {
        public static string Serialize(GameState state)
        {
            if (state == null)
            {
                return "null";
            }

            StringBuilder builder = new StringBuilder();
            builder.Append("{");
            builder.Append("\"week\":").Append(state.Week).Append(",");
            builder.Append("\"hdl\":{");
            builder.Append("\"h\":").Append(state.Hdl.H).Append(",");
            builder.Append("\"d\":").Append(state.Hdl.D).Append(",");
            builder.Append("\"l\":").Append(state.Hdl.L).Append("},");
            builder.Append("\"tickHistory\":[");
            AppendTickHistory(builder, state);
            builder.Append("],");
            builder.Append("\"provinces\":[");
            AppendProvinces(builder, state);
            builder.Append("],");
            builder.Append("\"event\":{");
            AppendEvent(builder, state);
            builder.Append("}");
            builder.Append("}");
            return builder.ToString();
        }

        private static void AppendTickHistory(StringBuilder builder, GameState state)
        {
            for (int i = 0; i < state.TickHistory.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append(",");
                }

                builder.Append("\"").Append(Escape(state.TickHistory[i])).Append("\"");
            }
        }

        private static void AppendProvinces(StringBuilder builder, GameState state)
        {
            ProvinceState[] provinces = new ProvinceState[state.Provinces.Count];
            state.Provinces.CopyTo(provinces);
            Array.Sort(
                provinces,
                (left, right) => string.Compare(left?.ProvinceId, right?.ProvinceId, StringComparison.Ordinal));

            for (int i = 0; i < provinces.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(",");
                }

                ProvinceState province = provinces[i];
                builder.Append("{");
                builder.Append("\"id\":\"").Append(Escape(province.ProvinceId)).Append("\",");
                builder.Append("\"phase\":\"").Append(province.Phase).Append("\",");
                builder.Append("\"pressure\":").Append(province.InfectionPressure).Append(",");
                builder.Append("\"casesMin\":").Append(province.EstimatedCasesMin).Append(",");
                builder.Append("\"casesMax\":").Append(province.EstimatedCasesMax).Append(",");
                builder.Append("\"mortality\":").Append(FormatFloat(province.Mortality)).Append(",");
                builder.Append("\"immunity\":").Append(FormatFloat(province.Immunity)).Append(",");
                builder.Append("\"compliance\":").Append(FormatFloat(province.Compliance)).Append(",");
                builder.Append("\"iso\":").Append(province.IsolationBedsPer1k).Append(",");
                builder.Append("\"care\":").Append(province.CareCapacityPer1k).Append(",");
                builder.Append("\"burial\":").Append(province.BurialCapacityPer1k).Append(",");
                builder.Append("\"risk\":[");
                AppendRiskContributions(builder, province);
                builder.Append("]");
                builder.Append("}");
            }
        }

        private static void AppendRiskContributions(StringBuilder builder, ProvinceState province)
        {
            if (province.RiskContributions == null || province.RiskContributions.Count == 0)
            {
                return;
            }

            string[] keys = new string[province.RiskContributions.Count];
            province.RiskContributions.Keys.CopyTo(keys, 0);
            Array.Sort(keys, StringComparer.Ordinal);

            for (int i = 0; i < keys.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(",");
                }

                string key = keys[i];
                builder.Append("{");
                builder.Append("\"k\":\"").Append(Escape(key)).Append("\",");
                builder.Append("\"v\":").Append(FormatFloat(province.RiskContributions[key]));
                builder.Append("}");
            }
        }

        private static void AppendEvent(StringBuilder builder, GameState state)
        {
            EventRuntimeState eventState = state.EventState;
            builder.Append("\"activeCardId\":\"").Append(Escape(eventState.ActiveCardId)).Append("\",");
            builder.Append("\"pendingCardId\":\"").Append(Escape(eventState.PendingCardId)).Append("\",");
            builder.Append("\"resolved\":[");
            AppendStringList(builder, eventState.ResolvedCardIds);
            builder.Append("],");
            builder.Append("\"completed\":[");
            AppendStringList(builder, eventState.CompletedChainIds);
            builder.Append("],");
            builder.Append("\"choices\":[");
            AppendPendingChoices(builder, eventState);
            builder.Append("]");
        }

        private static void AppendStringList(StringBuilder builder, System.Collections.Generic.IReadOnlyList<string> values)
        {
            if (values == null)
            {
                return;
            }

            for (int i = 0; i < values.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append(",");
                }

                builder.Append("\"").Append(Escape(values[i])).Append("\"");
            }
        }

        private static void AppendPendingChoices(StringBuilder builder, EventRuntimeState eventState)
        {
            if (eventState.PendingChoices == null || eventState.PendingChoices.Count == 0)
            {
                return;
            }

            EventChoiceSnapshot[] choices = new EventChoiceSnapshot[eventState.PendingChoices.Count];
            for (int i = 0; i < eventState.PendingChoices.Count; i++)
            {
                choices[i] = new EventChoiceSnapshot(eventState.PendingChoices[i].ChoiceId, eventState.PendingChoices[i].NextCardId);
            }

            Array.Sort(choices, (left, right) => string.Compare(left.ChoiceId, right.ChoiceId, StringComparison.Ordinal));

            for (int i = 0; i < choices.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(",");
                }

                builder.Append("{");
                builder.Append("\"choiceId\":\"").Append(Escape(choices[i].ChoiceId)).Append("\",");
                builder.Append("\"nextCardId\":\"").Append(Escape(choices[i].NextCardId)).Append("\"");
                builder.Append("}");
            }
        }

        private static string Escape(string value)
        {
            return value == null
                ? string.Empty
                : value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string FormatFloat(float value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private readonly struct EventChoiceSnapshot
        {
            public EventChoiceSnapshot(string choiceId, string nextCardId)
            {
                ChoiceId = choiceId ?? string.Empty;
                NextCardId = nextCardId ?? string.Empty;
            }

            public string ChoiceId { get; }

            public string NextCardId { get; }
        }
    }
}
