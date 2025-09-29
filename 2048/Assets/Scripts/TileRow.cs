using UnityEngine;

public class TileRow : MonoBehaviour
{
    //каждый р€д отслеживает наход€щиес€ в нем €чейки
    public TileCell[] cells {  get; private set; }

    private void Awake()
    {
        cells = GetComponentsInChildren<TileCell>();
    }
}
