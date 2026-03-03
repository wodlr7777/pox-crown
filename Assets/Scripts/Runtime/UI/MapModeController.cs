using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public enum MapMode
    {
        Risk = 0,
        Capacity = 1,
        EstimatedCases = 2,
        TransmissionRoute = 3,
        ComplianceOrder = 4,
        EconomicImpact = 5
    }

    public class MapModeController : MonoBehaviour
    {
        [SerializeField] private MapMode _currentMode = MapMode.Risk;

        public MapMode CurrentMode => _currentMode;

        public void SetMode(MapMode mode)
        {
            _currentMode = mode;
        }

        public void SetRiskMode()
        {
            SetMode(MapMode.Risk);
        }

        public void SetCapacityMode()
        {
            SetMode(MapMode.Capacity);
        }

        public void SetEstimatedCasesMode()
        {
            SetMode(MapMode.EstimatedCases);
        }

        public void SetTransmissionRouteMode()
        {
            SetMode(MapMode.TransmissionRoute);
        }

        public void SetComplianceOrderMode()
        {
            SetMode(MapMode.ComplianceOrder);
        }

        public void SetEconomicImpactMode()
        {
            SetMode(MapMode.EconomicImpact);
        }
    }
}
