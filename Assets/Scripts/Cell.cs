public enum BlockColor
{
    Blue = 0,
    Green,
    Pink,
    Purple,
    Red,
    Yellow,
    None = -1
}

public class Cell
{
    public int x, y; // x = m, y = n
    public BlockColor color;

    public UnityEngine.GameObject blockObject;

    public Cell(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public bool isEmpty => color == BlockColor.None;
}
