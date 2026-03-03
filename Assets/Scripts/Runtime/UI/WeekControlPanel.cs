using System.Collections.Generic;
using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Data;
using PoxAndCrown.Runtime.Simulation;
using System;
using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public class WeekControlPanel : MonoBehaviour
    {
        [SerializeField] private int _seedBase = 1000;

        private readonly List<LawDefinitionSO> _availableLaws = new List<LawDefinitionSO>();
        private WeeklyTickPipeline _pipeline;
        private GameState _state;

        public bool IsInitialized => _pipeline != null && _state != null;

        public GameState CurrentState => _state;

        public IReadOnlyList<LawDefinitionSO> AvailableLaws => _availableLaws;

        public void Initialize(WeeklyTickPipeline pipeline, GameState state)
        {
            Initialize(pipeline, state, null);
        }

        public void Initialize(
            WeeklyTickPipeline pipeline,
            GameState state,
            IReadOnlyList<LawDefinitionSO> availableLaws)
        {
            _pipeline = pipeline;
            _state = state;
            SyncAvailableLaws(availableLaws);
        }

        public bool NextWeek()
        {
            if (_pipeline == null || _state == null)
            {
                return false;
            }

            if (_state.EventState.IsAwaitingChoice)
            {
                return false;
            }

            _pipeline.Tick(_state, _seedBase + _state.Week);
            return true;
        }

        public bool SelectEventChoice(string choiceId)
        {
            if (_pipeline == null || _state == null)
            {
                return false;
            }

            try
            {
                return _pipeline.ResolvePendingEventChoice(_state, choiceId);
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        public bool ActivateLaw(string lawId)
        {
            if (!IsInitialized || string.IsNullOrWhiteSpace(lawId))
            {
                return false;
            }

            LawDefinitionSO selectedLaw = FindLawById(lawId);
            if (selectedLaw == null)
            {
                return false;
            }

            if (IsLawAlreadyActive(lawId))
            {
                return false;
            }

            if (!_state.Hdl.CanSpend(selectedLaw.WeeklyHdlCost))
            {
                return false;
            }

            try
            {
                _state.LawState.ActivateLaw(selectedLaw);
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        private LawDefinitionSO FindLawById(string lawId)
        {
            for (int i = 0; i < _availableLaws.Count; i++)
            {
                LawDefinitionSO law = _availableLaws[i];
                if (law == null)
                {
                    continue;
                }

                if (string.Equals(law.LawId, lawId, StringComparison.Ordinal))
                {
                    return law;
                }
            }

            return null;
        }

        private bool IsLawAlreadyActive(string lawId)
        {
            for (int i = 0; i < _state.LawState.ActiveLaws.Count; i++)
            {
                LawDefinitionSO activeLaw = _state.LawState.ActiveLaws[i];
                if (activeLaw == null)
                {
                    continue;
                }

                if (string.Equals(activeLaw.LawId, lawId, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private void SyncAvailableLaws(IReadOnlyList<LawDefinitionSO> availableLaws)
        {
            _availableLaws.Clear();
            if (availableLaws == null)
            {
                return;
            }

            for (int i = 0; i < availableLaws.Count; i++)
            {
                LawDefinitionSO law = availableLaws[i];
                if (law == null || string.IsNullOrWhiteSpace(law.LawId))
                {
                    continue;
                }

                _availableLaws.Add(law);
            }

            _availableLaws.Sort((left, right) =>
                string.Compare(left.LawId, right.LawId, StringComparison.Ordinal));
        }
    }
}
