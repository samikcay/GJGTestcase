using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    [Header("Board Settings")]
    [Range(2, 10)]
    public int width; // width = m
    [Range(2, 10)]
    public int height; // height = n
    [Range(2, 6)]
    public int colorCount; // renk sayýsý = k

    [Header("Visual Settings")]
    public GameObject blockPrefab;
    public Transform boardCenter;
    public float cellSpacing = 0.01f;

    [Header("Icon Thresholds")]
    public int thresholdA;
    public int thresholdB;
    public int thresholdC;

    private Cell[,] _grid; // arka planda bloklarý tutan dizi

    public Sprite[] sprites; // renklerin sprite'larý

    private void Start()
    {
        ObjectPool.Instance.FillPool(width * height);
        InitBoard();
        
        if (IsDeadLocked()) // baþlangýçta deadlock kontrolü yap
        {
            ShuffleBoard();
        }
    }

    void InitBoard()
    {
        _grid = new Cell[width, height];

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Cell newBlock = new Cell(i, j);

                newBlock.color = (BlockColor)Random.Range(0, colorCount);

                Vector3 pos = GetWorldPosition(i, j);

                GameObject blockObj = ObjectPool.Instance.GetObject();
                blockObj.name = $"Block [{i},{j}]";
                blockObj.transform.position = pos;
                blockObj.transform.rotation = Quaternion.identity;

                SpriteRenderer sr = blockObj.GetComponent<SpriteRenderer>();
                sr.sprite = sprites[(int)newBlock.color * 4];
                sr.sortingOrder = j - height;

                newBlock.blockObject = blockObj;
                _grid[i, j] = newBlock;

                Block blockScript = blockObj.GetComponent<Block>();
                if (blockScript != null)
                {
                    blockScript.Setup(i, j, this);
                }
            }
        }
        UpdateBlockIcons();
    }

    public void CellClicked(int x, int y)
    {
        Cell clickedCell = _grid[x, y];

        if (clickedCell.isEmpty) return;

        List<Cell> connectedCells = GetConnectedCells(x, y, clickedCell.color);

        if (connectedCells.Count >= 2)
        {
            Debug.Log($"Destroying {connectedCells.Count} blocks of color {clickedCell.color}");

            foreach (Cell cell in connectedCells)
            {
                DestroyBlock(cell.x, cell.y);
            }
        }
        else
        {
            Debug.Log("Not enough connected blocks to destroy.");
        }

        ApplyGravity();
    }

    void ApplyGravity()
    {
        for (int i = 0; i < width; i++)
        {
            int emptyCount = 0;

            // sütundaki boþ hücreleri say
            for (int j = 0; j < height; j++)
            {
                if (_grid[i, j].isEmpty)
                {
                    emptyCount++;
                }
                else if (emptyCount > 0)
                {
                    Cell currentCell = _grid[i, j];

                    int newY = j - emptyCount;

                    _grid[i, newY].color = currentCell.color;
                    _grid[i, newY].blockObject = currentCell.blockObject;

                    currentCell.color = BlockColor.None;
                    currentCell.blockObject = null;

                    Block blockScript = _grid[i, newY].blockObject.GetComponent<Block>();
                    blockScript.y = newY;

                    SpriteRenderer sr = blockScript.GetComponent<SpriteRenderer>();
                    sr.sortingOrder = newY - height;

                    Vector3 targetPos = GetWorldPosition(i, newY);
                    blockScript.MoveToPosition(targetPos);
                }
            }
            // yeni bloklarý oluþtur
            for (int k = 0; k < emptyCount; k++)
            {
                int newY = height - emptyCount + k;

                _grid[i, newY].color = (BlockColor)Random.Range(0, colorCount);

                Vector3 spawnPos = GetWorldPosition(i, height + k);
                Vector3 targerPos = GetWorldPosition(i, newY);

                GameObject newObj = ObjectPool.Instance.GetObject();
                newObj.name = $"Block [{i},{newY}]";
                newObj.transform.position = spawnPos;
                newObj.transform.rotation = Quaternion.identity;

                Block blockScript = newObj.GetComponent<Block>();
                blockScript.Setup(i, newY, this);

                SpriteRenderer sr = newObj.GetComponent<SpriteRenderer>();
                sr.sprite = sprites[(int)_grid[i, newY].color * 4];
                sr.sortingOrder = newY - height;

                _grid[i, newY].blockObject = newObj;

                blockScript.MoveToPosition(targerPos);
            }
        }
        StartCoroutine(CheckDeadlock());
    }

    IEnumerator CheckDeadlock()
    {
        
        yield return new WaitForSeconds(0.75f); // bloklarýn düþmesi ve yeni bloklarýn gelmesi için bekle (tam ayarlanmadý)

        UpdateBlockIcons();

        if (IsDeadLocked())
        {
            Debug.Log("Deadlock! Shuffling...");
            
            yield return new WaitForSeconds(0.5f); // ufak bir bekleme süresi ekle
            ShuffleBoard();
        }
    }
    // belirli bir renkteki baðlý hücreleri bulma (BFS)
    List<Cell> GetConnectedCells(int startX, int startY, BlockColor color)
    {
        List<Cell> result = new List<Cell>();

        bool[,] visited = new bool[width, height];

        Queue<Cell> queue = new Queue<Cell>();

        queue.Enqueue(_grid[startX, startY]);
        visited[startX, startY] = true;

        while (queue.Count > 0) // BFS döngüsü 
        {
            Cell current = queue.Dequeue();
            result.Add(current);

            int[] dirX = { 0, 0, 1, -1 };
            int[] dirY = { 1, -1, 0, 0 };

            for (int i = 0; i < 4; i++)
            {
                int nextX = current.x + dirX[i];
                int nextY = current.y + dirY[i];

                if (nextX >= 0 && nextX < width && nextY >= 0 && nextY < height)
                {
                    if (!visited[nextX, nextY])
                    {
                        Cell neighbor = _grid[nextX, nextY];

                        if (!neighbor.isEmpty && neighbor.color == color)
                        {
                            visited[nextX, nextY] = true;
                            queue.Enqueue(neighbor);
                        }
                    }
                }
            }
        }
        return result;
    }
    // blok ikonlarýný güncelleme
    void UpdateBlockIcons()
    {
        bool[,] visited = new bool[width, height];

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (visited[i, j] || _grid[i, j].isEmpty)
                    continue;

                List<Cell> connectedCells = GetConnectedCells(i, j, _grid[i, j].color);

                foreach (Cell c in connectedCells)
                {
                    visited[c.x, c.y] = true;
                }

                int iconLevel = 0;
                int count = connectedCells.Count;

                if (count > thresholdC)
                    iconLevel = 3;
                else if (count > thresholdB)
                    iconLevel = 2;
                else if (count > thresholdA)
                    iconLevel = 1;

                foreach (Cell c in connectedCells)
                {
                    SpriteRenderer sr = c.blockObject.GetComponent<SpriteRenderer>();

                    // renk * 4 + ikon seviyesi(A, B, C deðiþkenleri)
                    int spriteIndex = (int)c.color * 4 + iconLevel;

                    if (spriteIndex < sprites.Length)
                    {
                        sr.sprite = sprites[spriteIndex];
                    }
                }
            }
        }
    }
    // board'u karýþtýrma
    public void ShuffleBoard()
    {
        List<BlockColor> allColors = new List<BlockColor>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!_grid[x, y].isEmpty)
                {
                    allColors.Add(_grid[x, y].color);
                }
            }
        }

        // garanti çift belirleyip listeden çýkarma
        BlockColor pairColor = BlockColor.None;
        bool pairFound = false;

        Dictionary<BlockColor, int> colors = new Dictionary<BlockColor, int>();
        foreach (BlockColor c in allColors)
        {
            if (!colors.ContainsKey(c)) 
                colors[c] = 0;
            colors[c]++;

            if (colors[c] >= 2)
            {
                pairColor = c;
                pairFound = true;
                break;
            }
        }
        
        if (pairFound) // çift bulunduysa çýkar, bulunmadýysa ilk rengi al
        {
            allColors.Remove(pairColor);
            allColors.Remove(pairColor);
        }
        else
        {
            if (allColors.Count > 0)
            {
                pairColor = allColors[0];
                allColors.RemoveAt(0);
            }
        }

        for (int i = 0; i < allColors.Count; i++) // listeyi karýþtýr
        {
            BlockColor temp = allColors[i];
            int rand = Random.Range(i, allColors.Count);
            allColors[i] = allColors[rand];
            allColors[rand] = temp;
        }
        // çift seçip onlar için rastgele iki bitiþik pozisyon seçme
        int pairX1 = Random.Range(0, width);
        int pairY1 = Random.Range(0, height);

        List<Vector2Int> validNeighbors = new List<Vector2Int>();
        
        if (pairX1 > 0) validNeighbors.Add(new Vector2Int(pairX1 - 1, pairY1)); // Sol
        if (pairX1 < width - 1) validNeighbors.Add(new Vector2Int(pairX1 + 1, pairY1)); // Sað
        if (pairY1 > 0) validNeighbors.Add(new Vector2Int(pairX1, pairY1 - 1)); // Aþaðý
        if (pairY1 < height - 1) validNeighbors.Add(new Vector2Int(pairX1, pairY1 + 1)); // Yukarý

        Vector2Int chosenNeighbor = validNeighbors[Random.Range(0, validNeighbors.Count)];
        int pairX2 = chosenNeighbor.x;
        int pairY2 = chosenNeighbor.y;

        int listIndex = 0;
        SetCellColor(pairX1, pairY1, pairColor);
        SetCellColor(pairX2, pairY2, pairColor);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if ((x == pairX1 && y == pairY1) || (x == pairX2 && y == pairY2)) continue;

                if (!_grid[x, y].isEmpty)
                {
                    if (listIndex < allColors.Count)
                    {
                        SetCellColor(x, y, allColors[listIndex]);
                        listIndex++;
                    }
                }
            }
        }
        UpdateBlockIcons();
    }
    // deadlock kontrolü
    bool IsDeadLocked()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Cell current = _grid[i, j];

                // sadece sað ve üst komþularý kontrol ediyoruz
                // böylelikle iki kez kontrol etmiyoruz

                // sað komþu
                if (i + 1 < width)
                {
                    Cell right = _grid[i + 1, j];
                    if (!right.isEmpty && right.color == current.color)
                        return false;
                }

                // üst komþu
                if (j + 1 < height)
                {
                    Cell up = _grid[i, j + 1];
                    if (!up.isEmpty && up.color == current.color)
                        return false;
                }
            }
        }
        return true; // çift bulunamadýysa deadlock var demektir, true döner
    }

    void DestroyBlock(int x, int y)
    {
        Cell cell = _grid[x, y];
        if (!cell.isEmpty)
        {
            ObjectPool.Instance.ReturnObject(cell.blockObject);

            cell.color = BlockColor.None;
            cell.blockObject = null;
        }
    }
    // blok prefab'ýnýn boyutuna ve hücre boþluklarýna göre hücrenin dünya pozisyonunu hesaplama
    Vector3 GetWorldPosition(int x, int y)
    {
        float cellSize = blockPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        float boardWidth = (width * cellSize) + ((width - 1) * cellSpacing);
        float boardHeight = (height * cellSize) + ((height - 1) * cellSpacing);
        Vector3 startPos = boardCenter.position
            - new Vector3(boardWidth / 2, boardHeight / 2, 0)
            + new Vector3(cellSize / 2, cellSize / 2, 0);

        return startPos + new Vector3(x * (cellSize + cellSpacing), y * (cellSize + cellSpacing), 0);
    }
    // hücrenin rengini ayarlama, aþýrý gerekli deðil ama kodun okunabilirliði için eklendi
    void SetCellColor(int x, int y, BlockColor color)
    {
        _grid[x, y].color = color;

        if (_grid[x, y].blockObject != null)
        {
            SpriteRenderer sr = _grid[x, y].blockObject.GetComponent<SpriteRenderer>();
            int defaultSpriteIndex = (int)color * 4;
            if (defaultSpriteIndex < sprites.Length)
                sr.sprite = sprites[defaultSpriteIndex];
        }
    }
}
