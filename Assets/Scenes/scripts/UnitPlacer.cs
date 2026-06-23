using UnityEngine;

public class UnitPlacer : MonoBehaviour
{
    public GameObject unitPrefab;
    public UnitData unitDataToPlace; // какой юнит ставим (пока один тип для теста)

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (GridManager.Instance.TryGetCellFromWorldPos(worldPos, out int row, out int col))
            {
                TryPlaceUnit(row, col);
            }
        }
    }

    void TryPlaceUnit(int row, int col)
    {
        if (!GridManager.Instance.IsSlotFree(row, col))
        {
            Debug.Log("Клетка занята!");
            return;
        }

        if (!CoinManager.Instance.TrySpendCoins(unitDataToPlace.cost))
        {
            Debug.Log("Недостаточно монет!");
            return;
        }

        Vector2 pos = GridManager.Instance.GetWorldPosition(row, col);
        GameObject unitObj = Instantiate(unitPrefab, pos, Quaternion.identity);

        Unit unit = unitObj.GetComponent<Unit>();
        unit.data = unitDataToPlace;
        unit.row = row;
        unit.col = col;

        GridManager.Instance.SetSlotOccupied(row, col, unitObj);
    }
}