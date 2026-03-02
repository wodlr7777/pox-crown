using PoxAndCrown.Runtime.Domain;
using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public class ProvinceViewBinder : MonoBehaviour
    {
        [SerializeField] private string _provinceId = string.Empty;
        [SerializeField] private SpriteRenderer _renderer;

        public string ProvinceId => _provinceId;

        public void InitializeBinding(string provinceId, SpriteRenderer spriteRenderer)
        {
            _provinceId = provinceId;
            _renderer = spriteRenderer;
        }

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
                    float capacity = CalculateCapacityScore(state);
                    _renderer.color = Color.Lerp(Color.red, Color.cyan, capacity);
                    break;
            }
        }

        public static float CalculateCapacityScore(ProvinceState state)
        {
            if (state == null)
            {
                return 0f;
            }

            float weighted = (0.4f * state.IsolationBedsPer1k)
                + (0.4f * state.CareCapacityPer1k)
                + (0.2f * state.BurialCapacityPer1k);

            return Mathf.Clamp01(weighted / 8f);
        }
    }
}
