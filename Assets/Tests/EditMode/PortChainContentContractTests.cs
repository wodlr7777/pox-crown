using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using UnityEditor;

namespace PoxAndCrown.Tests.EditMode
{
    public class PortChainContentContractTests
    {
        private const string PortChainId = "PORT_CHAIN_A";
        private const string PortChainFolder = "Assets/Data/Events/PortChainA";
        private const string RootCardId = "PORT_CHAIN_A_CARD_01";

        private static readonly IReadOnlyDictionary<string, NextCardPair> ExpectedNextMap =
            new Dictionary<string, NextCardPair>(StringComparer.Ordinal)
            {
                ["PORT_CHAIN_A_CARD_01"] = new NextCardPair("PORT_CHAIN_A_CARD_02", "PORT_CHAIN_A_CARD_03"),
                ["PORT_CHAIN_A_CARD_02"] = new NextCardPair("PORT_CHAIN_A_CARD_04", "PORT_CHAIN_A_CARD_05"),
                ["PORT_CHAIN_A_CARD_03"] = new NextCardPair("PORT_CHAIN_A_CARD_05", "PORT_CHAIN_A_CARD_06"),
                ["PORT_CHAIN_A_CARD_04"] = new NextCardPair("PORT_CHAIN_A_CARD_07", "PORT_CHAIN_A_CARD_08"),
                ["PORT_CHAIN_A_CARD_05"] = new NextCardPair("PORT_CHAIN_A_CARD_08", "PORT_CHAIN_A_CARD_09"),
                ["PORT_CHAIN_A_CARD_06"] = new NextCardPair("PORT_CHAIN_A_CARD_09", "PORT_CHAIN_A_CARD_07"),
                ["PORT_CHAIN_A_CARD_07"] = new NextCardPair("PORT_CHAIN_A_CARD_10", "PORT_CHAIN_A_CARD_10"),
                ["PORT_CHAIN_A_CARD_08"] = new NextCardPair("PORT_CHAIN_A_CARD_10", "PORT_CHAIN_A_CARD_10"),
                ["PORT_CHAIN_A_CARD_09"] = new NextCardPair("PORT_CHAIN_A_CARD_10", "PORT_CHAIN_A_CARD_10"),
                ["PORT_CHAIN_A_CARD_10"] = new NextCardPair(string.Empty, string.Empty)
            };

        private static readonly IReadOnlyDictionary<string, ChoiceSpecPair> ExpectedChoiceMap =
            new Dictionary<string, ChoiceSpecPair>(StringComparer.Ordinal)
            {
                ["PORT_CHAIN_A_CARD_01"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "봉쇄 우선", EventEffectType.AdjustInfectionPressure, -5, new ResourceCost(1, 0, 0)),
                    new ChoiceSpec("B", "물류 우선", EventEffectType.AdjustCompliance, 4, new ResourceCost(0, 1, 0))),
                ["PORT_CHAIN_A_CARD_02"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "선박 격리", EventEffectType.AdjustInfectionPressure, -4, new ResourceCost(1, 0, 1)),
                    new ChoiceSpec("B", "검문 완화", EventEffectType.AdjustCompliance, 3, new ResourceCost(0, 1, 0))),
                ["PORT_CHAIN_A_CARD_03"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "항만 통제", EventEffectType.AdjustInfectionPressure, -3, new ResourceCost(1, 1, 0)),
                    new ChoiceSpec("B", "상인 협의", EventEffectType.AdjustInfectionPressure, -1, new ResourceCost(0, 1, 0))),
                ["PORT_CHAIN_A_CARD_04"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "군경 투입", EventEffectType.AdjustCompliance, -4, new ResourceCost(0, 0, 1)),
                    new ChoiceSpec("B", "길드 자치", EventEffectType.AdjustCompliance, 2, new ResourceCost(0, 1, 0))),
                ["PORT_CHAIN_A_CARD_05"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "검역선 확대", EventEffectType.AdjustInfectionPressure, -4, new ResourceCost(1, 1, 0)),
                    new ChoiceSpec("B", "항구 분산", EventEffectType.AdjustCompliance, 5, new ResourceCost(0, 1, 1))),
                ["PORT_CHAIN_A_CARD_06"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "야간 통행 금지", EventEffectType.AdjustInfectionPressure, -2, new ResourceCost(1, 0, 0)),
                    new ChoiceSpec("B", "시장 시간제", EventEffectType.AdjustCompliance, 4, new ResourceCost(0, 2, 0))),
                ["PORT_CHAIN_A_CARD_07"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "강제 격리", EventEffectType.AdjustInfectionPressure, -5, new ResourceCost(2, 0, 1)),
                    new ChoiceSpec("B", "자율 신고", EventEffectType.AdjustCompliance, 2, new ResourceCost(0, 1, 1))),
                ["PORT_CHAIN_A_CARD_08"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "창고 봉쇄", EventEffectType.AdjustInfectionPressure, -3, new ResourceCost(1, 1, 1)),
                    new ChoiceSpec("B", "분산 적재", EventEffectType.AdjustCompliance, 6, new ResourceCost(0, 2, 1))),
                ["PORT_CHAIN_A_CARD_09"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "선원 이동 차단", EventEffectType.AdjustInfectionPressure, -4, new ResourceCost(2, 0, 0)),
                    new ChoiceSpec("B", "증명서 통행", EventEffectType.AdjustInfectionPressure, -1, new ResourceCost(0, 1, 1))),
                ["PORT_CHAIN_A_CARD_10"] = new ChoiceSpecPair(
                    new ChoiceSpec("A", "전면 봉쇄", EventEffectType.AdjustInfectionPressure, -6, new ResourceCost(2, 1, 1)),
                    new ChoiceSpec("B", "단계 완화", EventEffectType.AdjustCompliance, 7, new ResourceCost(0, 2, 2)))
            };

        [Test]
        public void PortChainA_HasTenCards_AndSingleRoot()
        {
            List<EventCardDefinitionSO> cards = LoadPortChainCards();

            Assert.AreEqual(10, cards.Count);
            Assert.AreEqual(1, cards.Count(card => card.IsRoot));
            Assert.AreEqual(RootCardId, cards.Single(card => card.IsRoot).CardId);

            for (int i = 0; i < cards.Count; i++)
            {
                EventCardDefinitionSO card = cards[i];
                Assert.AreEqual(2, card.Choices.Count, card.CardId);
                Assert.IsNotNull(FindChoice(card, "A"), card.CardId);
                Assert.IsNotNull(FindChoice(card, "B"), card.CardId);
            }
        }

        [Test]
        public void PortChainA_GraphMapping_MatchesSpec()
        {
            Dictionary<string, EventCardDefinitionSO> cardsById = LoadPortChainCards()
                .ToDictionary(card => card.CardId, card => card, StringComparer.Ordinal);

            foreach (KeyValuePair<string, NextCardPair> expected in ExpectedNextMap)
            {
                Assert.IsTrue(cardsById.TryGetValue(expected.Key, out EventCardDefinitionSO card), expected.Key);
                Assert.AreEqual(expected.Value.NextA, FindChoice(card, "A").NextCardId, expected.Key);
                Assert.AreEqual(expected.Value.NextB, FindChoice(card, "B").NextCardId, expected.Key);
            }
        }

        [Test]
        public void PortChainA_AllNodesReachable_AndAcyclic()
        {
            Dictionary<string, EventCardDefinitionSO> cardsById = LoadPortChainCards()
                .ToDictionary(card => card.CardId, card => card, StringComparer.Ordinal);

            HashSet<string> visiting = new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> visited = new HashSet<string>(StringComparer.Ordinal);
            bool hasCycle = false;

            Traverse(RootCardId);

            Assert.IsFalse(hasCycle, "Port 체인에 순환이 존재합니다.");
            Assert.AreEqual(cardsById.Count, visited.Count, "루트에서 도달하지 못하는 카드가 있습니다.");

            void Traverse(string cardId)
            {
                if (hasCycle || string.IsNullOrWhiteSpace(cardId))
                {
                    return;
                }

                Assert.IsTrue(cardsById.ContainsKey(cardId), $"존재하지 않는 다음 카드 ID: {cardId}");
                if (visited.Contains(cardId))
                {
                    return;
                }

                if (!visiting.Add(cardId))
                {
                    hasCycle = true;
                    return;
                }

                EventCardDefinitionSO current = cardsById[cardId];
                Traverse(FindChoice(current, "A").NextCardId);
                Traverse(FindChoice(current, "B").NextCardId);

                visiting.Remove(cardId);
                visited.Add(cardId);
            }
        }

        [Test]
        public void PortChainA_EffectAndCostMatrix_MatchesSpec()
        {
            Dictionary<string, EventCardDefinitionSO> cardsById = LoadPortChainCards()
                .ToDictionary(card => card.CardId, card => card, StringComparer.Ordinal);

            foreach (KeyValuePair<string, ChoiceSpecPair> expectedCard in ExpectedChoiceMap)
            {
                Assert.IsTrue(cardsById.TryGetValue(expectedCard.Key, out EventCardDefinitionSO card), expectedCard.Key);
                AssertChoiceSpec(card, expectedCard.Value.SpecA);
                AssertChoiceSpec(card, expectedCard.Value.SpecB);
            }
        }

        private static void AssertChoiceSpec(EventCardDefinitionSO card, ChoiceSpec expected)
        {
            EventChoiceDefinition choice = FindChoice(card, expected.ChoiceId);
            Assert.IsNotNull(choice, $"{card.CardId}:{expected.ChoiceId}");
            Assert.AreEqual(expected.Label, choice.Label, $"{card.CardId}:{expected.ChoiceId}:Label");
            Assert.AreEqual(1, choice.Effects.Count, $"{card.CardId}:{expected.ChoiceId}:Effects");

            EventEffectDefinition effect = choice.Effects[0];
            Assert.AreEqual(expected.EffectType, effect.EffectType, $"{card.CardId}:{expected.ChoiceId}:EffectType");
            Assert.AreEqual(expected.Value, effect.Value, $"{card.CardId}:{expected.ChoiceId}:Value");
            Assert.AreEqual(expected.Cost.H, effect.Cost.H, $"{card.CardId}:{expected.ChoiceId}:CostH");
            Assert.AreEqual(expected.Cost.D, effect.Cost.D, $"{card.CardId}:{expected.ChoiceId}:CostD");
            Assert.AreEqual(expected.Cost.L, effect.Cost.L, $"{card.CardId}:{expected.ChoiceId}:CostL");
        }

        private static List<EventCardDefinitionSO> LoadPortChainCards()
        {
            string[] guids = AssetDatabase.FindAssets("t:EventCardDefinitionSO", new[] { PortChainFolder });
            List<EventCardDefinitionSO> cards = new List<EventCardDefinitionSO>(guids.Length);
            for (int i = 0; i < guids.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                EventCardDefinitionSO card = AssetDatabase.LoadAssetAtPath<EventCardDefinitionSO>(assetPath);
                if (card != null && string.Equals(card.ChainId, PortChainId, StringComparison.Ordinal))
                {
                    cards.Add(card);
                }
            }

            cards.Sort((left, right) => string.Compare(left.CardId, right.CardId, StringComparison.Ordinal));
            return cards;
        }

        private static EventChoiceDefinition FindChoice(EventCardDefinitionSO card, string choiceId)
        {
            for (int i = 0; i < card.Choices.Count; i++)
            {
                EventChoiceDefinition choice = card.Choices[i];
                if (string.Equals(choice.ChoiceId, choiceId, StringComparison.Ordinal))
                {
                    return choice;
                }
            }

            return null;
        }

        private readonly struct NextCardPair
        {
            public NextCardPair(string nextA, string nextB)
            {
                NextA = nextA;
                NextB = nextB;
            }

            public string NextA { get; }

            public string NextB { get; }
        }

        private readonly struct ChoiceSpecPair
        {
            public ChoiceSpecPair(ChoiceSpec specA, ChoiceSpec specB)
            {
                SpecA = specA;
                SpecB = specB;
            }

            public ChoiceSpec SpecA { get; }

            public ChoiceSpec SpecB { get; }
        }

        private readonly struct ChoiceSpec
        {
            public ChoiceSpec(
                string choiceId,
                string label,
                EventEffectType effectType,
                int value,
                ResourceCost cost)
            {
                ChoiceId = choiceId;
                Label = label;
                EffectType = effectType;
                Value = value;
                Cost = cost;
            }

            public string ChoiceId { get; }

            public string Label { get; }

            public EventEffectType EffectType { get; }

            public int Value { get; }

            public ResourceCost Cost { get; }
        }
    }
}
