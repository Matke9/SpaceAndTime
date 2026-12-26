using UnityEngine;

public class Draggable : MonoBehaviour
{
    public Collider2D wallCollider;

    [SerializeField] private TileDefinition _definition;
    [SerializeField] public GameObject outerBrim;

    DragDropSystem dragDropSystem;

    public TileDefinition Definition => _definition;
    public bool IsMovable => _definition != null && _definition.isMovable;

    private void Start()
    {
        if (_definition == null)
            Debug.LogError($"{name} has no TileDefinition assigned; it can't be moved.", this);

        dragDropSystem = FindFirstObjectByType<DragDropSystem>();
        wallCollider = GetComponent<CompositeCollider2D>();

        Vector3Int cellPos = dragDropSystem.grid.WorldToCell(transform.position);
        Vector2Int gridPos = new Vector2Int(cellPos.x, cellPos.y);
        dragDropSystem.draggableObjects.Add(gridPos, gameObject);

        Vector3 startPos = dragDropSystem.grid.CellToWorld(new Vector3Int(gridPos.x, gridPos.y, 0));
        startPos.x += 1f;
        startPos.y += 1f;
        startPos.z = 0;
        transform.position = startPos;

        dragDropSystem.UpdateTileAndNeighbors(gridPos);

        outerBrim.transform.localRotation = Quaternion.Euler(0, 0, -transform.rotation.eulerAngles.z);
    }
}
