using PoxAndCrown.Runtime.Domain;
using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public class ProvinceViewBinder : MonoBehaviour
    {
        [SerializeField] private string _provinceId = string.Empty;
        [SerializeField] private SpriteRenderer _renderer;

        public string ProvinceId => _provinceId;

        public void Bind(ProvinceState state, MapMode mode)
        {
            if (_renderer == null || state == null)
            {
                return;
            }

            switch (mode)
            {
                case MapMode.Risk:
                    _renderer.color = Color.Lerp(Color.green, Color.red, state.InfectionPressure / 100f);
                    break;
                case MapMode.Capacity:
                    float capacity = Mathf.Clamp01(state.CareCapacityPer1k / 10f);
                    _renderer.color = Color.Lerp(Color.red, Color.cyan, capacity);
                    break;
            }
        }
    }
}

