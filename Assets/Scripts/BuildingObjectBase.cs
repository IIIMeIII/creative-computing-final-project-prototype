using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Buildable", menuName = "BuildableObjects/Create Buildable Object")]
public class BuildingObjectBase : ScriptableObject {
    // [SerializeField] allows the variable to be saved and makes it available in the unity editor
    [SerializeField] BuildingCategory category;
    [SerializeField] TileBase tileBase;

    // getters for each variable
    public BuildingCategory Category { get { return category; } }
    public TileBase TileBase { get { return tileBase; } }
}
