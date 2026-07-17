using UnityEngine;

// A simple data container to hold information about each individual cell
public class GridNode
{
    public Vector3 worldPosition;
    public int row;
    public int column;
    public bool isOccupied;
    public GameObject occupant; // Stores a reference to the defender sitting here

    public GridNode(Vector3 position, int r, int c)
    {
        worldPosition = position;
        row = r;
        column = c;
        isOccupied = false;
         occupant = null;
    }
}

public class GridManager : MonoBehaviour
{
    // --- SINGLETON PATTERN ---
    // This allows other scripts (like WaveManager or PlacementManager) to find the grid instantly!
    public static GridManager Instance { get; private set; }

    [Header("Grid Layout Dimensions")]
    [SerializeField] private int rows = 8;
    [SerializeField] private int columns = 16;

    // --- PUBLIC ACCESSORS ---
    // Exposes the row and column counts to external scripts so WaveManager can read "GridHeight"
    public int GridHeight => rows;
    public int GridWidth => columns;

    [Header("Calibration Targets")]
    [SerializeField] private Transform topLeftTarget;
    [SerializeField] private Transform bottomRightTarget;

    [Header("Warp Compensation")]
    [Range(0.5f, 1.2f)] [SerializeField] private float edgeColumnWidthFactor = 1.05f;

    [Header("Visual Blueprint")]
    [SerializeField] private GameObject tilePrefab;

    // The master 2D array data grid that other scripts can read!
    private GridNode[,] gridMatrix;

    private void Awake()
    {
        // Setup the singleton instance on boot
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (topLeftTarget != null && bottomRightTarget != null)
            GenerateCalibratedGrid();
    }

    private void GenerateCalibratedGrid()
    {
        gridMatrix = new GridNode[rows, columns];

        Vector3 startPos = topLeftTarget.position;
        Vector3 endPos = bottomRightTarget.position;
        Vector3 totalVector = endPos - startPos;

        Vector3 rightAxis = topLeftTarget.right;
        Vector3 forwardAxis = topLeftTarget.forward;

        float totalWidth = Vector3.Dot(totalVector, rightAxis);
        float totalLength = Vector3.Dot(totalVector, forwardAxis);

        float cellWidth = totalWidth / (columns - 1 + (2 * edgeColumnWidthFactor - 2)); 
        float cellLength = Mathf.Abs(totalLength / (rows - 1));

        for (int r = 0; r < rows; r++)
        {
            float currentXOffset = 0f;
            for (int c = 0; c < columns; c++)
            {
                float dynamicWidth = cellWidth;
                if (c == 0 || c == columns - 1) dynamicWidth *= edgeColumnWidthFactor;

                Vector3 worldOffset = (rightAxis * currentXOffset) + (forwardAxis * (-r * cellLength));
                Vector3 spawnPos = startPos + worldOffset;
                spawnPos.y = startPos.y + 0.02f;

                // 1. Store this exact position into our data matrix map!
                gridMatrix[r, c] = new GridNode(spawnPos, r, c);

                if (tilePrefab != null)
                {
                    GameObject spawnedTile = Instantiate(tilePrefab, spawnPos, topLeftTarget.rotation);
                    spawnedTile.transform.localScale = new Vector3(
                        (Mathf.Abs(dynamicWidth) / 10f) * 0.94f,  
                        1f, 
                        (Mathf.Abs(cellLength) / 10f) * 0.94f
                    );
                    spawnedTile.transform.SetParent(this.transform);
                }

                currentXOffset += dynamicWidth;
            }
        }
        Debug.Log("Gameplay Logic Grid Matrix successfully generated!");
    }

    // A helper function we can call later to find a node by row/col coordinates
    public GridNode GetNode(int row, int col)
    {
        if (row >= 0 && row < rows && col >= 0 && col < columns)
            return gridMatrix[row, col];
        return null;
    }
}