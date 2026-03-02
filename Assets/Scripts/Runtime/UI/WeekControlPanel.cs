using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Simulation;
using System;
using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public class WeekControlPanel : MonoBehaviour
    {
        [SerializeField] private int _seedBase = 1000;

        private WeeklyTickPipeline _pipeline;
        private GameState _state;

        public bool IsInitialized => _pipeline != null && _state != null;

        public GameState CurrentState => _state;

        public void Initialize(WeeklyTickPipeline pipeline, GameState state)
        {
            _pipeline = pipeline;
            _state = state;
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
    }
}
