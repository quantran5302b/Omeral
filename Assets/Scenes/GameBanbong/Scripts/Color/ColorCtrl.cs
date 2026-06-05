using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorCtrl : MonoBehaviour
{
    [SerializeField] private ColorType colorType;
    private Color currentColor;
    [SerializeField] private SpriteRenderer spriterenderer;

    [SerializeField] private Sprite yellowColor;
    [SerializeField] private Sprite redSprite;
    [SerializeField] private Sprite blueSprite;
    [SerializeField] private Sprite whiteSprite;

    void Awake()
    {
        this.LoadColor();
    }
    public ColorType GetWallColor()
    {
        return colorType;
    }
    private void LoadColor()
    {
        switch (colorType)
        {
            case ColorType.Yellow:
                currentColor = Color.yellow;
                spriterenderer.sprite = yellowColor;
                break;
            case ColorType.Red:
                currentColor = Color.red;
                spriterenderer.sprite = redSprite;
                break;
            case ColorType.White:
                currentColor = Color.white;
                spriterenderer.sprite = whiteSprite;
                break;
        }

    }
    public void SetColor(ColorType newColorType)
    {
        colorType = newColorType;
        LoadColor();
    }
}
