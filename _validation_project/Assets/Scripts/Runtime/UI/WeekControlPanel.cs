using PoxAndCrown.Runtime.Domain;
using PoxAndCrown.Runtime.Simulation;
using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public class WeekControlPanel : MonoBehaviour
    {
        [SerializeField] private int _seedBase = 1000;

        private WeeklyTickPipeline _pipeline;
        private GameState _state;

        public void Initialize(WeeklyTickPipeline pipeline, GameState state)
        {
            _pipeline = pipeline;
            _state = state;
        }

        public void NextWeek()
        {
            if (_pipeline == null || _state == null)
            {
                return;
            }

            _pipeline.Tick(_state, _seedBase + _state.Week);
        }
    }
}

