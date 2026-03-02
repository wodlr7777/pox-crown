using System;
using System.Collections.Generic;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Simulation.Random;

namespace PoxAndCrown.Runtime.Events
{
    public class EventEngine
    {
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

        public void ProcessWeek(GameState state, ISeededRandom seededRandom)
        {
            if (state == null || _cardsById.Count == 0)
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

            EventChoiceDefinition selectedChoice = currentCard.Choices.Count > 0
                ? (EventChoiceDefinition)currentCard.Choices[0]
                : null;
            if (selectedChoice == null)
            {
                state.EventState.ActiveCardId = null;
                return;
            }

            EventEffectInterpreter interpreter = new EventEffectInterpreter(state.Hdl);
            for (int i = 0; i < selectedChoice.Effects.Count; i++)
            {
                EventEffectDefinition effect = selectedChoice.Effects[i];
                ProvinceState target = FindTargetProvince(state, effect.TargetProvinceId);
                interpreter.ApplyEffect(effect, target);
            }

            state.EventState.ResolvedCardIds.Add(currentCard.CardId);
            state.EventState.ActiveCardId = string.IsNullOrWhiteSpace(selectedChoice.NextCardId)
                ? null
                : selectedChoice.NextCardId;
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

            if (_rootCardByChain.TryGetValue("PORT_CHAIN_A", out string rootCardId))
            {
                state.EventState.ActiveCardId = rootCardId;
            }
        }

        private static ProvinceState FindTargetProvince(GameState state, string provinceId)
        {
            if (string.IsNullOrWhiteSpace(provinceId))
            {
                return null;
            }

            for (int i = 0; i < state.Provinces.Count; i++)
            {
                if (string.Equals(state.Provinces[i].ProvinceId, provinceId, StringComparison.Ordinal))
                {
                    return state.Provinces[i];
                }
            }

            return null;
        }
    }
}

