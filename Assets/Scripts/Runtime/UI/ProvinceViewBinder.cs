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

            float score = GetModeScore(state, mode);

            switch (mode)
            {
                case MapMode.Risk:
                    _renderer.color = Color.Lerp(Color.green, Color.red, score);
                    break;
                case MapMode.Capacity:
                    _renderer.color = Color.Lerp(Color.red, Color.cyan, score);
                    break;
            }
        }

        public static float GetModeScore(ProvinceState state, MapMode mode)
        {
            if (state == null)
            {
                return 0f;
            }

            switch (mode)
            {
                case MapMode.Risk:
                    return Mathf.Clamp01(state.InfectionPressure / 100f);
                case MapMode.Capacity:
                    return CalculateCapacityScore(state);
                default:
                    return 0f;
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
