 using UnityEngine;

public class TileCell : MonoBehaviour
{
   //ѕолучаем и отдаем координаты каждой конкретной €чейки в сетке
    public Vector2Int coordinates { get; set; }

    //ќтслеживаем путь плитки (в какой конкретно €чейке она сейчас находитс€)
    public Tile tile { get; set; }

    //ѕровер€ем зан€тые и свободные €чейки в сетке
    public bool empty => tile == null;
    public bool occupied => tile != null;
}
