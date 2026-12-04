using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Viewport 폭에 맞춰 GridLayoutGroup의 CellSize와 Content 높이를 자동 보정하여
/// 다양한 모바일 화면 비율(16:9, 19.5:9, 20:9 등)에서도 슬롯이 화면 밖으로 나가지 않도록 유지합니다.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(GridLayoutGroup))]
public class ResponsiveGridFitter : MonoBehaviour
{
    [SerializeField] private int _columns = 3;
    [SerializeField] private float _heightToWidthRatio = 0.96f;
    [SerializeField] private float _spacingRatio = 0.032f;
    [SerializeField] private float _horizontalPaddingRatio = 0.02f;
    [SerializeField] private float _verticalPadding = 16f;

    private GridLayoutGroup _grid;
    private RectTransform _rectTransform;
    private RectTransform _parentRect;
    private float _lastWidth = -1f;

    private void OnEnable()
    {
        CacheRefs();
        FitNow();
    }

    private void OnRectTransformDimensionsChange()
    {
        FitNow();
    }

    private void Update()
    {
        if (_parentRect == null) CacheRefs();
        if (_parentRect != null && !Mathf.Approximately(_parentRect.rect.width, _lastWidth))
        {
            FitNow();
        }
    }

    private void CacheRefs()
    {
        if (_grid == null) _grid = GetComponent<GridLayoutGroup>();
        if (_rectTransform == null) _rectTransform = GetComponent<RectTransform>();
        if (transform.parent != null) _parentRect = transform.parent as RectTransform;
    }

    public void FitNow()
    {
        CacheRefs();
        if (_grid == null || _rectTransform == null || _parentRect == null || _columns <= 0)
        {
            return;
        }

        float viewWidth = _parentRect.rect.width;
        if (viewWidth <= 10f)
        {
            return;
        }

        _lastWidth = viewWidth;

        int padX = Mathf.RoundToInt(viewWidth * _horizontalPaddingRatio);
        int padY = Mathf.RoundToInt(_verticalPadding);
        float spacing = Mathf.Round(viewWidth * _spacingRatio);

        float usableWidth = viewWidth - (padX * 2f) - spacing * (_columns - 1);
        if (usableWidth <= 10f)
        {
            return;
        }

        float cellW = Mathf.Floor(usableWidth / _columns);
        float cellH = Mathf.Floor(cellW * _heightToWidthRatio);

        _grid.padding = new RectOffset(padX, padX, padY, padY);
        _grid.spacing = new Vector2(spacing, spacing);
        _grid.cellSize = new Vector2(cellW, cellH);
        _grid.childAlignment = TextAnchor.UpperCenter;
        _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _grid.constraintCount = _columns;

        int activeChildren = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf) activeChildren++;
        }

        int rows = Mathf.Max(1, Mathf.CeilToInt((float)activeChildren / _columns));
        float totalHeight = (rows * cellH) + (Mathf.Max(0, rows - 1) * spacing) + (padY * 2f);

        _rectTransform.anchorMin = new Vector2(0f, 1f);
        _rectTransform.anchorMax = new Vector2(1f, 1f);
        _rectTransform.pivot = new Vector2(0.5f, 1f);
        _rectTransform.anchoredPosition = new Vector2(0f, _rectTransform.anchoredPosition.y);
        _rectTransform.sizeDelta = new Vector2(0f, totalHeight);
    }
}
