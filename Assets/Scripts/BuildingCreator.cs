using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class BuildingCreator : Singleton<BuildingCreator> {
    // selected object will be drawn onto these tilemaps 
    [SerializeField] Tilemap previewMap, defaultMap;

    PlayerControls playerControls;
    TileBase tileBase;
    BuildingObjectBase selectedObject;
    Camera _camera;

    Vector2 mousePos;
    // used to store grid position
    Vector3Int currentGridPos;
    Vector3Int prevGridPos;

    bool isHolding; // check if the mouse button is being held down

    protected override void Awake() {
        // call original Awake function
        base.Awake();
        playerControls = new PlayerControls();
        _camera = Camera.main;
    }

    private void Update() {
        // only happens if an object has been selected
        if(selectedObject != null) {
            // transform current mouse position to world position
            Vector3 pos = _camera.ScreenToWorldPoint(mousePos);
            Vector3Int gridPos = previewMap.WorldToCell(pos);   // stores what cell pos is in

            // if cell has different value to current grid pos
            if(gridPos != currentGridPos) {
                prevGridPos = currentGridPos;   // store previous value
                currentGridPos = gridPos;   // replace with new pos
                UpdatePreviewMap();

                if(isHolding) {
                    DrawTile();
                }
            }
        }
    }

    // enable/disable player inputs
    private void OnEnable() {
        playerControls.Enable();
        // call according function when input has been performed
        playerControls.Editor.MousePos.performed += OnMouseMove;
        playerControls.Editor.MouseLeftClick.started += OnLeftClick;
        playerControls.Editor.MouseLeftClick.canceled += OnLeftClick;
        playerControls.Editor.MouseLeftClick.performed += OnLeftClick;
        playerControls.Editor.MouseRightClick.performed += OnRightClick;
    }

    private void OnDisable() {
        playerControls.Disable();
        // remove call to functions
        playerControls.Editor.MousePos.performed -= OnMouseMove;
        playerControls.Editor.MouseLeftClick.started -= OnLeftClick;
        playerControls.Editor.MouseLeftClick.canceled -= OnLeftClick;
        playerControls.Editor.MouseLeftClick.performed -= OnLeftClick;
        playerControls.Editor.MouseRightClick.performed -= OnRightClick;
    }


    // setter will be helpful if the information of the object changes
    private BuildingObjectBase SelectedObject {
        set {
            selectedObject = value;
            // if tileBase isn't null, set as TileBase variable, else set as null
            tileBase = selectedObject != null ? selectedObject.TileBase : null;
            // instantly replace old tile
            UpdatePreviewMap();
        }
    }

    private Tilemap tilemap {
        get {
            if(selectedObject != null && selectedObject.Category.Tilemap != null) {
                // return tilemap if the selected object is not null and has a tilemap
                return selectedObject.Category.Tilemap;
            }

            return defaultMap;
        }
    }

    // get item information from BuildingButtonHandler
    public void ObjectSelected(BuildingObjectBase obj) {
        SelectedObject = obj;
    }

    private void OnMouseMove(InputAction.CallbackContext context) {
        // read the current Vector 2 value and assign it to mousePos
        mousePos = context.ReadValue<Vector2>();
    }

    private void OnLeftClick(InputAction.CallbackContext context) {
        Debug.Log(context.interaction + "/" + context.phase); // print what phase the current action is in

        // only call draw function if a tile has been selcted and mouse is not over another object
        if(selectedObject != null && !EventSystem.current.IsPointerOverGameObject()) {
            // set isHolding as true if the mouse button is being held down
            if(context.phase == InputActionPhase.Started) {
                isHolding = true;
                DrawTile();
            }
            // if the interaction was cancelled or performed
            else if(context.phase == InputActionPhase.Performed || context.phase == InputActionPhase.Canceled) {
                isHolding = false;
            }
        }
    }

    private void OnRightClick(InputAction.CallbackContext context) {
        // deselect current tile
        SelectedObject = null;
    }

    private void DrawTile() {
        // select tilemap
        tilemap.SetTile(currentGridPos, tileBase);
    }

    private void UpdatePreviewMap() {
        // remove old tile and set current tile to current mouse pos
        previewMap.SetTile(prevGridPos, null);
        previewMap.SetTile(currentGridPos, tileBase);
    }
}