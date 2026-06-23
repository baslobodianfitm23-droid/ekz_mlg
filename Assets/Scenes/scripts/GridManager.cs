using UnityEngine;
public class GridManager : MonoBehaviour
{
    public static GridManager Instance;
    public int rows = 5;
    public int columns = 6;
    public float cellWidth = 1.5f;
    public float cellHeight = 1.5f;
    public Vector2 origin = new Vector2(-4f, 3f);
    private GameObject[,] occupiedSlots;
    void Awake()
    {
        Instance = this;
        occupiedSlots = new GameObject[rows, columns];
    }
    public Vector2 GetWorldPosition(int row, int col)
    {
        float x = origin.x + col * cellWidth;
        float y = origin.y - row * cellHeight;
        return new Vector2(x, y);
    }
    public bool IsSlotFree(int row, int col)
    {
        if (row < 0 || row >= rows || col < 0 || col >= columns) return false;
        return occupiedSlots[row, col] == null;
    }
    public void SetSlotOccupied(int row, int col, GameObject unit)
    {
        occupiedSlots[row, col] = unit;
    }
    public void ClearSlot(int row, int col)
    {
        occupiedSlots[row, col] = null;
    }
    public bool TryGetCellFromWorldPos(Vector2 worldPos, out int row, out int col)
    {
        col = Mathf.RoundToInt((worldPos.x - origin.x) / cellWidth);
        row = Mathf.RoundToInt((origin.y - worldPos.y) / cellHeight);
        return row >= 0 && row < rows && col >= 0 && col < columns;
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector2 pos = GetWorldPosition(r, c);
                Gizmos.DrawWireCube(pos, new Vector3(cellWidth * 0.9f, cellHeight * 0.9f, 0));
            }
        }
    }
}