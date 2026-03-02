using System.Collections.Generic;
using UnityEngine;

namespace PoxAndCrown.Runtime.Data
{
    [CreateAssetMenu(
        fileName = "ProvinceDefinition",
        menuName = "PoxAndCrown/Data/Province Definition")]
    public class ProvinceDefinitionSO : ScriptableObject
    {
        [SerializeField] private string _provinceId = string.Empty;
        [SerializeField] private string _displayName = string.Empty;
        [SerializeField] private int[] _populationByStrata = new int[4];
        [SerializeField] private float _urbanization;
        [SerializeField] private float _density;
        [SerializeField] private float _sanitation;
        [SerializeField] private float _tradeExposure;
        [SerializeField] private float _mobility;
        [SerializeField] private float _compliance = 50f;
        [SerializeField] private int _isolationBedsPer1k;
        [SerializeField] private int _careCapacityPer1k;
        [SerializeField] private int _burialCapacityPer1k;
        [SerializeField] private bool _isPort;
        [SerializeField] private List<string> _adjacentProvinceIds = new List<string>();

        public string ProvinceId => _provinceId;
        public string DisplayName => _displayName;
        public int[] PopulationByStrata => _populationByStrata;
        public float Urbanization => _urbanization;
        public float Density => _density;
        public float Sanitation => _sanitation;
        public float TradeExposure => _tradeExposure;
        public float Mobility => _mobility;
        public float Compliance => _compliance;
        public int IsolationBedsPer1k => _isolationBedsPer1k;
        public int CareCapacityPer1k => _careCapacityPer1k;
        public int BurialCapacityPer1k => _burialCapacityPer1k;
        public bool IsPort => _isPort;
        public IReadOnlyList<string> AdjacentProvinceIds => _adjacentProvinceIds;
    }
}

