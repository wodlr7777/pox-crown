using System;
using System.Collections.Generic;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Simulation.Random;

namespace PoxAndCrown.Runtime.Events
{
    public class EventEngine
    {
        private const string PortChainId = "PORT_CHAIN_A";

        private readonly Dictionary<string, EventCardDefinitionSO> _cardsById;
        private readonly Dictionary<string, string> _rootCardByChain;

        public EventEngine(IReadOnlyList<EventCardDefinitionSO> cards)
        {
            _cardsById = new Dictionary<string, EventCardDefinitionSO>(StringComparer.Ordinal);
            _rootCardByChain = new Dictionary<string, string>(StringComparer.Ordinal);

            if (cards == null)
            {
                return;
            }

            for (int i = 0; i < cards.Count; i++)
            {
                EventCardDefinitionSO card = cards[i];
                if (card == null || string.IsNullOrWhiteSpace(card.CardId))
                {
                    continue;
                }

                _cardsById[card.CardId] = card;
                if (card.IsRoot && !string.IsNullOrWhiteSpace(card.ChainId))
                {
                    _rootCardByChain[card.ChainId] = card.CardId;
                }
            }
        }

        public static EventEngine CreateForTests(IReadOnlyList<EventCardDefinitionSO> cards)
        {
            return new EventEngine(cards);
        }

        public void TryStartWeekEvent(GameState state, ISeededRandom seededRandom)
        {
            if (state == null || _cardsById.Count == 0)
            {
                return;
            }

            if (state.EventState.IsAwaitingChoice)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(state.EventState.ActiveCardId))
            {
                TryTriggerPortChain(state);
            }

            if (string.IsNullOrWhiteSpace(state.EventState.ActiveCardId))
            {
                return;
            }

            if (!_cardsById.TryGetValue(state.EventState.ActiveCardId, out EventCardDefinitionSO currentCard))
            {
                state.EventState.ActiveCardId = null;
                return;
            }

            state.EventState.PendingCardId = currentCard.CardId;
            state.EventState.PendingChoices.Clear();
            for (int i = 0; i < currentCard.Choices.Count; i++)
            {
                state.EventState.PendingChoices.Add(currentCard.Choices[i]);
            }

            state.EventState.ActiveCardId = null;
        }

        public bool ApplyPlayerChoice(GameState state, string choiceId)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (!state.EventState.IsAwaitingChoice)
            {
                throw new InvalidOperationException("선택 가능한 이벤트 카드가 없습니다.");
            }

            if (!_cardsById.TryGetValue(state.EventState.PendingCardId, out EventCardDefinitionSO currentCard))
            {
                state.EventState.ClearPending();
                return false;
            }

            EventChoiceDefinition selectedChoice = FindChoiceById(currentCard, choiceId);
            if (selectedChoice == null)
            {
                throw new InvalidOperationException("유효하지 않은 이벤트 선택지입니다.");
            }

            EventEffectInterpreter interpreter = new EventEffectInterpreter(state.Hdl);
            for (int i = 0; i < selectedChoice.Effects.Count; i++)
            {
                EventEffectDefinition effect = selectedChoice.Effects[i];
                ProvinceState target = FindTargetProvince(state, effect.TargetProvinceId);
                interpreter.ApplyEffect(effect, target);
            }

            state.EventState.ResolvedCardIds.Add(currentCard.CardId);
            state.EventState.ClearPending();

            bool isTerminalChoice = string.IsNullOrWhiteSpace(selectedChoice.NextCardId);
            if (isTerminalChoice)
            {
                state.EventState.MarkChainCompleted(currentCard.ChainId);
            }

            state.EventState.ActiveCardId = isTerminalChoice ? null : selectedChoice.NextCardId;

            return true;
        }

        private void TryTriggerPortChain(GameState state)
        {
            bool hasOutbreakPort = false;
            for (int i = 0; i < state.Provinces.Count; i++)
            {
                ProvinceState province = state.Provinces[i];
                if (province.IsPort && province.Phase >= DiseasePhase.Outbreak)
                {
                    hasOutbreakPort = true;
                    break;
                }
            }

            if (!hasOutbreakPort)
            {
                return;
            }

            if (state.EventState.IsChainCompleted(PortChainId))
            {
                return;
            }

            if (_rootCardByChain.TryGetValue(PortChainId, out string rootCardId))
            {
                state.EventState.ActiveCardId = rootCardId;
            }
        }

        private static ProvinceState FindTargetProvince(GameState state, string provinceId)
        {
            if (string.IsNullOrWhiteSpace(provinceId))
            {
                return FindHighestRiskPort(state);
            }

            if (string.Equals(provinceId, "PORT_HIGHEST_RISK", StringComparison.Ordinal))
            {
                return FindHighestRiskPort(state);
            }

            for (int i = 0; i < state.Provinces.Count; i++)
            {
                if (string.Equals(state.Provinces[i].ProvinceId, provinceId, StringComparison.Ordinal))
                {
                    return state.Provinces[i];
                }
            }

            return FindHighestRiskPort(state);
        }

        private static ProvinceState FindHighestRiskPort(GameState state)
        {
            ProvinceState selected = null;
            int maxPressure = int.MinValue;
            for (int i = 0; i < state.Provinces.Count; i++)
            {
                ProvinceState province = state.Provinces[i];
                if (!province.IsPort)
                {
                    continue;
                }

                if (province.InfectionPressure > maxPressure)
                {
                    maxPressure = province.InfectionPressure;
                    selected = province;
                }
            }

            return selected;
        }

        private static EventChoiceDefinition FindChoiceById(EventCardDefinitionSO currentCard, string choiceId)
        {
            for (int i = 0; i < currentCard.Choices.Count; i++)
            {
                EventChoiceDefinition choice = (EventChoiceDefinition)currentCard.Choices[i];
                if (string.Equals(choice.ChoiceId, choiceId, StringComparison.Ordinal))
                {
                    return choice;
                }
            }

            return null;
        }
    }
}
