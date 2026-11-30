using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FSFrame
{
    // Content 和行模板都以顶部为锚点和轴心，行高取自模板。
    [RequireComponent(typeof(ScrollRect))]
    public class UIVirtualList : MonoBehaviour
    {
        [SerializeField] private RectTransform rowTemplate;
        [SerializeField, Min(0)] private float spacing;

        private readonly List<RectTransform> rows = new List<RectTransform>();
        private ScrollRect scrollRect;
        private Action<RectTransform, int> bindRow;
        private float stride;
        private int itemCount;
        private int firstIndex;
        private int visibleCount = -1;

        private void OnEnable()
        {
            scrollRect = GetComponent<ScrollRect>();
            scrollRect.onValueChanged.AddListener(OnScroll);
            Refresh();
        }

        private void OnDisable()
        {
            scrollRect.onValueChanged.RemoveListener(OnScroll);
        }

        public void SetItems(int count, Action<RectTransform, int> bind)
        {
            scrollRect = GetComponent<ScrollRect>();
            itemCount = count;
            bindRow = bind;
            stride = rowTemplate.rect.height + spacing;
            Debug.Assert(rowTemplate.rect.height > 0f, "行模板需要固定的正高度", this);
            rowTemplate.gameObject.SetActive(false);
            scrollRect.StopMovement();
            scrollRect.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                Mathf.Max(0f, count * stride - spacing));
            scrollRect.content.anchoredPosition = new Vector2(scrollRect.content.anchoredPosition.x, 0f);
            visibleCount = -1;
            Refresh();
        }

        private void OnScroll(Vector2 position)
        {
            Refresh();
        }

        private void OnRectTransformDimensionsChange()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (stride <= 0f || !isActiveAndEnabled) return;

            int count = Mathf.Min(itemCount, Mathf.CeilToInt(scrollRect.viewport.rect.height / stride) + 1);
            int first = Mathf.Clamp(Mathf.FloorToInt(scrollRect.content.anchoredPosition.y / stride), 0, itemCount - count);
            if (first == firstIndex && count == visibleCount) return;

            if (count != visibleCount)
            {
                while (rows.Count < count)
                    rows.Add(Instantiate(rowTemplate, scrollRect.content));
                for (int i = count; i < rows.Count; i++)
                    rows[i].gameObject.SetActive(false);
            }

            for (int i = first; i < first + count; i++)
            {
                if (visibleCount == count && i >= firstIndex && i < firstIndex + count) continue;
                // 取模让仍在视口内的索引继续使用同一行，仅重新绑定滚入的行。
                RectTransform row = rows[i % count];
                row.anchoredPosition = new Vector2(row.anchoredPosition.x, -i * stride);
                row.gameObject.SetActive(true);
                bindRow(row, i);
            }
            firstIndex = first;
            visibleCount = count;
        }
    }
}
