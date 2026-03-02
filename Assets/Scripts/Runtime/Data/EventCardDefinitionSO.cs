using System.Collections.Generic;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Events;
using UnityEngine;

namespace PoxAndCrown.Runtime.Data
{
    [CreateAssetMenu(
        fileName = "EventCardDefinition",
        menuName = "PoxAndCrown/Data/Event Card Definition")]
    public class EventCardDefinitionSO : ScriptableObject
    {
        [SerializeField] private string _cardId = string.Empty;
        [SerializeField] private string _chainId = string.Empty;
        [SerializeField] private bool _isRoot;
        [SerializeField] private List<EventChoiceDefinition> _choices = new List<EventChoiceDefinition>();

        public string CardId => _cardId;
        public string ChainId => _chainId;
        public bool IsRoot => _isRoot;
        public IReadOnlyList<EventChoiceDefinition> Choices => _choices;

        public static List<EventCardDefinitionSO> CreateLinearChainForTests(string chainId, int count)
        {
            List<EventCardDefinitionSO> cards = new List<EventCardDefinitionSO>();
            for (int i = 0; i < count; i++)
            {
                EventCardDefinitionSO card = CreateInstance<EventCardDefinitionSO>();
                card._chainId = chainId;
                card._cardId = $"{chainId}_CARD_{i + 1}";
                card._isRoot = i == 0;

                string next = i == count - 1 ? string.Empty : $"{chainId}_CARD_{i + 2}";
                EventEffectDefinition strictEffect = new EventEffectDefinition(
                    EventEffectType.AdjustInfectionPressure,
                    "P-PORT-01",
                    i == count - 1 ? -5 : -4,
                    new ResourceCost(1, 0, 0));
                EventEffectDefinition softEffect = new EventEffectDefinition(
                    EventEffectType.AdjustInfectionPressure,
                    "P-PORT-01",
                    i == count - 1 ? -2 : -1,
                    new ResourceCost(0, 1, 0));
                EventChoiceDefinition strictChoice = new EventChoiceDefinition("A", "강경 대응", next, new List<EventEffectDefinition> { strictEffect });
                EventChoiceDefinition softChoice = new EventChoiceDefinition("B", "완화 대응", next, new List<EventEffectDefinition> { softEffect });
                card._choices = new List<EventChoiceDefinition> { strictChoice, softChoice };
                cards.Add(card);
            }

            return cards;
        }
    }
}
