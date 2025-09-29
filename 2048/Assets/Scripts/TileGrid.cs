using UnityEngine;

public class TileGrid : MonoBehaviour
{
    //отслеживает все ряды и все ячейки
    public TileRow[] rows {  get; private set; }
    public TileCell[] cells { get; private set; }

    public int size => cells.Length;

    public int height => rows.Length;

    public int width => size/height;

    private void Awake()
    {
        rows = GetComponentsInChildren<TileRow>();
        cells = GetComponentsInChildren<TileCell>();
    }

    private void Start()
    {
        //задаем координаты всем ячейкам в сетке
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].cells.Length; x++)
            {
                rows[y].cells[x].coordinates = new Vector2Int(x, y);
            }

        }
    }

    //берет координаты плитки в сетке
    public TileCell GetCell(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return rows[y].cells[x];
        } else 
        {
            return null;
        }
    }

    //берет новые координаты плитки по направлению ее движения 
    public TileCell GetCell(Vector2Int coordinates)
    {
        return GetCell(coordinates.x, coordinates.y);
    }

    //берет координаты "соседней" плитки в сетке
    public TileCell GetAdjacentCell(TileCell cell, Vector2Int direction)
    {
        Vector2Int coordinates = cell.coordinates;
        coordinates.x += direction.x;
        coordinates.y -= direction.y;

        return GetCell(coordinates);
    }
    
    //помогает найти случайную свободную ячейку в сетке
    public TileCell GetRandomEmptyCell()
    {
        int index = Random.Range(0, cells.Length);
        int startingIndex = index;
        
        while (cells[index].occupied)
        {
            index++;

            if(index >= cells.Length)
            {
                index = 0;
            }

            if(index == startingIndex)
            {
                return null;
            }
        }

        return cells[index];
    }

}
