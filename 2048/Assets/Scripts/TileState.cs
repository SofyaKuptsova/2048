using UnityEngine;

[CreateAssetMenu(menuName = "Tile State")]
//Структура данных, которая будет определять цвет фона и текста плитки;
public class TileState : ScriptableObject 
{
    public Color backgroundColor;

    public Color textColor;
}
