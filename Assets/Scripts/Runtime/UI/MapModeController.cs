using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public enum MapMode
    {
        Risk = 0,
        Capacity = 1
    }

    public class MapModeController : MonoBehaviour
    {
        [SerializeField] private MapMode _currentMode = MapMode.Risk;

        public MapMode CurrentMode => _currentMode;

        public void SetRiskMode()
        {
            _currentMode = MapMode.Risk;
        }

        public void SetCapacityMode()
        {
            _currentMode = MapMode.Capacity;
        }
    }
}

