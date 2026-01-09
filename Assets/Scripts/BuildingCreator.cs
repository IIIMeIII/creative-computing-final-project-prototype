using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class BuildingCreator : Singleton<BuildingCreator>
{
    // selected object will be drawn onto this tilemap 
    [SerializeField] Tilemap previewMap, defaultMap;

    PlayerControls playerControls;
    TileBase tileBase;
    BuildingObjectBase selectedObject;
    Camera _camera;

    Vector2 mousePos;
    // used to store grid position
    Vector3Int currentgridPos;
    Vector3Int prevgridPos;

    protected override void Awake()
    {
        // call original Awake function
        base.Awake();
        playerControls = new PlayerControls();
        _camera = Camera.main;
    }

    private void Update()
    {
        // only happens if an object has been selected
        if(selectedObject != null)
        {
            // transform current mouse position to world position
            Vector3 pos = _camera.ScreenToWorldPoint(mousePos);
            Vector3Int gridPos = previewMap.WorldToCell(pos);   // stores what cell pos is in

            // if cell has different value to current grid pos
            if (gridPos != currentgridPos)
            {
                // store previous value
                prevgridPos = currentgridPos;
                // replace with new pos
                currentgridPos = gridPos;

                UpdatePreviewMap();
            }
        }
    }

    // will be helpful if the information of the object changes
    private BuildingObjectBase SelectedObject 
    { 
        set { 
            selectedObject = value; 
            // if tileBase isn't null, set as TileBase variable, else set as null
            tileBase = selectedObject != null ? selectedObject.TileBase : null;
            // instantly replace old tile
            UpdatePreviewMap();
        } 
    }

    // enable/disable player inputs
    private void OnEnable()
    {
        playerControls.Enable();
        // call according function when input has been performed
        playerControls.Editor.MousePos.performed += OnMouseMove;
        playerControls.Editor.MouseLeftClick.performed += OnLeftClick;
        playerControls.Editor.MouseRightClick.performed += OnRightClick;
    }
    private void OnDisable()
    {
        playerControls.Disable();
        // remove call to functions
        playerControls.Editor.MousePos.performed -= OnMouseMove;
        playerControls.Editor.MouseLeftClick.performed -= OnLeftClick;
        playerControls.Editor.MouseRightClick.performed -= OnRightClick;
    }

    private void OnMouseMove(InputAction.CallbackContext context)
    {
        // read the current Vector 2 value and assign it to mousePos
        mousePos = context.ReadValue<Vector2>();
    }

    private void OnLeftClick(InputAction.CallbackContext context)
    {
        // only call draw function if a tile has been selcted and mouse is not over another object
        if (selectedObject != null && !EventSystem.current.IsPointerOverGameObject())
        {
            HandleDrawing();
        }
    }

    private void OnRightClick(InputAction.CallbackContext context)
    {
        // deselect current tile
        SelectedObject = null;
    }

    // get item information from BuildingButtonHandler
    public void ObjectSelected(BuildingObjectBase obj)
    {
       SelectedObject = obj;
    }

    private void HandleDrawing()
    {
        DrawTile();
    }

    private void DrawTile()
    {
        // select tilemap
        defaultMap.SetTile(currentgridPos, tileBase);
    }
    private void UpdatePreviewMap()
    {
        // remove old tile and set current tile to current mouse pos
        previewMap.SetTile(prevgridPos, null);
        previewMap.SetTile(currentgridPos, tileBase);
    }
}