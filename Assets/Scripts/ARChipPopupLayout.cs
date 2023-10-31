using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ARChipPopupLayout : MonoBehaviour
{
    RectTransform rectTransform;
    // Start is called before the first frame update
    [Header("Padding")]
    [SerializeField] float left;
    [SerializeField] float right;
    [SerializeField] float top;
    [SerializeField] float bottom;
    [Space]
    [SerializeField] Vector2 spacing;
    [Space]
    [Header("Constraint")]
    [SerializeField] float columnCount;
    [SerializeField] float rowCount;

    [SerializeField] Sprite arChipSprite;
    Vector2 cellSize;
    Vector3 cellScale;
    Vector3 startPos;

    private void Start()
    {
        cellSize.x = (rectTransform.rect.width - left - right - (spacing.x * (columnCount - 1))) / columnCount;
        cellSize.y = (rectTransform.rect.height - top - bottom - (spacing.y * (rowCount - 1))) / rowCount;

        Vector3 spriteSize = arChipSprite.bounds.size;
        cellScale.x = cellSize.x / spriteSize.x;
        cellScale.y = cellSize.y / spriteSize.y;
        cellScale.z = 1.0f;


    }

    private void OnEnable()
    {
        startPos.x = rectTransform.anchoredPosition.x + left;
        startPos.y = rectTransform.anchoredPosition.y + top;
        startPos.z = 0.0f;
    }

    public void setPos(Transform arChip)
    {
        arChip.position = startPos;
        arChip.localScale = cellScale;

        startPos.x += cellSize.x + spacing.x;

        if (startPos.x >= rectTransform.anchoredPosition.x + rectTransform.rect.width - right)
        {
            startPos.x = rectTransform.anchoredPosition.x + left;
            startPos.y += cellSize.y + spacing.y;
        }
    }
}
