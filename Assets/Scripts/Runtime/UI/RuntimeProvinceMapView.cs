using System.Collections.Generic;
using PoxAndCrown.Runtime.Domain;
using UnityEngine;

namespace PoxAndCrown.Runtime.UI
{
    public class RuntimeProvinceMapView : MonoBehaviour
    {
        [SerializeField] private int _columns = 5;
        [SerializeField] private Vector2 _origin = new Vector2(-6f, 3.5f);
        [SerializeField] private Vector2 _spacing = new Vector2(2.5f, -1.8f);
        [SerializeField] private Vector2 _nodeScale = new Vector2(1.9f, 1.4f);

        private readonly Dictionary<string, ProvinceViewBinder> _binders = new Dictionary<string, ProvinceViewBinder>();
        private readonly List<GameObject> _spawnedNodes = new List<GameObject>();

        private Sprite _defaultSprite;

        public int BinderCount => _binders.Count;

        public string SelectedProvinceId { get; private set; } = string.Empty;

        public void Initialize(IReadOnlyList<ProvinceState> provinces)
        {
            _binders.Clear();
            ClearSpawnedNodes();
            SelectedProvinceId = string.Empty;

            if (provinces == null || provinces.Count == 0)
            {
                return;
            }

            if (_defaultSprite == null)
            {
                _defaultSprite = Sprite.Create(
                    Texture2D.whiteTexture,
                    new Rect(0f, 0f, 1f, 1f),
                    new Vector2(0.5f, 0.5f),
                    1f);
            }

            int columnCount = Mathf.Max(1, _columns);
            string firstProvinceId = string.Empty;
            for (int i = 0; i < provinces.Count; i++)
            {
                ProvinceState province = provinces[i];
                if (province == null || string.IsNullOrWhiteSpace(province.ProvinceId))
                {
                    continue;
                }

                GameObject node = new GameObject($"Province_{province.ProvinceId}");
                node.transform.SetParent(transform, false);

                int row = i / columnCount;
                int col = i % columnCount;
                node.transform.localPosition = new Vector3(
                    _origin.x + (col * _spacing.x),
                    _origin.y + (row * _spacing.y),
                    0f);
                node.transform.localScale = new Vector3(_nodeScale.x, _nodeScale.y, 1f);

                SpriteRenderer renderer = node.AddComponent<SpriteRenderer>();
                renderer.sprite = _defaultSprite;
                renderer.color = Color.gray;
                renderer.sortingOrder = 10;
                node.AddComponent<BoxCollider2D>();

                ProvinceViewBinder binder = node.AddComponent<ProvinceViewBinder>();
                binder.InitializeBinding(province.ProvinceId, renderer);
                binder.ProvinceSelected += OnProvinceSelected;

                _binders[province.ProvinceId] = binder;
                _spawnedNodes.Add(node);

                if (string.IsNullOrWhiteSpace(firstProvinceId))
                {
                    firstProvinceId = province.ProvinceId;
                }
            }

            if (!string.IsNullOrWhiteSpace(firstProvinceId))
            {
                SelectedProvinceId = firstProvinceId;
            }
        }

        public void Refresh(MapMode mode, IReadOnlyList<ProvinceState> provinces)
        {
            if (provinces == null || provinces.Count == 0)
            {
                return;
            }

            for (int i = 0; i < provinces.Count; i++)
            {
                ProvinceState province = provinces[i];
                if (province == null)
                {
                    continue;
                }

                if (_binders.TryGetValue(province.ProvinceId, out ProvinceViewBinder binder))
                {
                    binder.Bind(province, mode);
                }
            }
        }

        public bool TrySelectProvince(string provinceId)
        {
            if (string.IsNullOrWhiteSpace(provinceId))
            {
                return false;
            }

            if (!_binders.ContainsKey(provinceId))
            {
                return false;
            }

            SelectedProvinceId = provinceId;
            return true;
        }

        private void ClearSpawnedNodes()
        {
            foreach (KeyValuePair<string, ProvinceViewBinder> pair in _binders)
            {
                if (pair.Value != null)
                {
                    pair.Value.ProvinceSelected -= OnProvinceSelected;
                }
            }

            for (int i = 0; i < _spawnedNodes.Count; i++)
            {
                if (_spawnedNodes[i] == null)
                {
                    continue;
                }

                if (Application.isPlaying)
                {
                    Destroy(_spawnedNodes[i]);
                }
                else
                {
                    DestroyImmediate(_spawnedNodes[i]);
                }
            }

            _spawnedNodes.Clear();
            SelectedProvinceId = string.Empty;
        }

        private void OnProvinceSelected(string provinceId)
        {
            TrySelectProvince(provinceId);
        }
    }
}
