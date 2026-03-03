using System;
using PoxAndCrown.Runtime.Domain;
using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public class ProvinceViewBinder : MonoBehaviour
    {
        [SerializeField] private string _provinceId = string.Empty;
        [SerializeField] private SpriteRenderer _renderer;

        public string ProvinceId => _provinceId;

        public event Action<string> ProvinceSelected;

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
                case MapMode.EstimatedCases:
                case MapMode.TransmissionRoute:
                case MapMode.EconomicImpact:
                    _renderer.color = Color.Lerp(Color.green, Color.red, score);
                    break;
                case MapMode.Capacity:
                case MapMode.ComplianceOrder:
                    _renderer.color = Color.Lerp(Color.red, Color.cyan, score);
                    break;
                default:
                    _renderer.color = Color.Lerp(Color.green, Color.red, score);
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
                case MapMode.EstimatedCases:
                    return CalculateEstimatedCasesScore(state);
                case MapMode.TransmissionRoute:
                    return CalculateTransmissionRouteScore(state);
                case MapMode.ComplianceOrder:
                    return CalculateComplianceOrderScore(state);
                case MapMode.EconomicImpact:
                    return CalculateEconomicImpactScore(state);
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

        public static float CalculateEstimatedCasesScore(ProvinceState state)
        {
            if (state == null)
            {
                return 0f;
            }

            float averageCases = (state.EstimatedCasesMin + state.EstimatedCasesMax) * 0.5f;
            float population = Mathf.Max(1f, state.TotalPopulation());
            float ratio = averageCases / population;
            return Mathf.Clamp01(ratio / 0.075f);
        }

        public static float CalculateTransmissionRouteScore(ProvinceState state)
        {
            if (state == null)
            {
                return 0f;
            }

            float weighted = (0.45f * state.TradeExposure)
                + (0.35f * state.Mobility)
                + (0.20f * state.Density)
                + (state.IsPort ? 8f : 0f);

            return Mathf.Clamp01(weighted / 108f);
        }

        public static float CalculateComplianceOrderScore(ProvinceState state)
        {
            if (state == null)
            {
                return 0f;
            }

            float proxy = (0.7f * state.Compliance) + (0.3f * (100f - state.InfectionPressure));
            return Mathf.Clamp01(proxy / 100f);
        }

        public static float CalculateEconomicImpactScore(ProvinceState state)
        {
            if (state == null)
            {
                return 0f;
            }

            float proxy = (0.45f * state.TradeExposure)
                + (0.35f * state.InfectionPressure)
                + (0.20f * (100f - state.Compliance));
            return Mathf.Clamp01(proxy / 100f);
        }

        public void TriggerSelection()
        {
            if (string.IsNullOrWhiteSpace(_provinceId))
            {
                return;
            }

            ProvinceSelected?.Invoke(_provinceId);
        }

        private void OnMouseDown()
        {
            TriggerSelection();
        }
    }
}
