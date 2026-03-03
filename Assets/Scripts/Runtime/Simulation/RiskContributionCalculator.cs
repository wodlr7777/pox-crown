using System.Collections.Generic;
using System.Linq;
using System;
using PoxAndCrown.Runtime.Domain;

namespace PoxAndCrown.Runtime.Simulation
{
    public sealed class RiskContributionItem
    {
        public RiskContributionItem(string name, float value)
        {
            Name = name;
            Value = value;
        }

        public string Name { get; }

        public float Value { get; }
    }

    public sealed class RiskContributionSummary
    {
        public RiskContributionSummary(List<RiskContributionItem> items, float total)
        {
            Items = items;
            Total = total;
        }

        public List<RiskContributionItem> Items { get; }

        public float Total { get; }
    }

    public static class RiskContributionCalculator
    {
        public static RiskContributionSummary GetTopContributors(ProvinceState province, int topN)
        {
            if (province == null || province.RiskContributions == null || province.RiskContributions.Count == 0)
            {
                return new RiskContributionSummary(new List<RiskContributionItem>(), 0f);
            }

            float total = province.RiskContributions.Values.Sum();
            List<RiskContributionItem> items = province.RiskContributions
                .OrderByDescending(pair => System.Math.Abs(pair.Value))
                .ThenBy(pair => pair.Key, StringComparer.Ordinal)
                .Take(topN)
                .Select(pair => new RiskContributionItem(pair.Key, pair.Value))
                .ToList();

            return new RiskContributionSummary(items, total);
        }
    }
}
