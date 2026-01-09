using UnityEngine;
using UnityEngine.Tilemaps;

// buildable object properties
public enum Category
{
    Floor,
    Wall,
    Obstacle
}

[CreateAssetMenu(fileName = "Buildable", menuName = "BuildableObjects/Create Buildable Object")]
public class BuildingObjectBase : ScriptableObject
{
    // [SerializeField] allows the variable to be saved and makes it available in the unity editor
    [SerializeField] Category category;
    [SerializeField] TileBase tileBase;

    // getters for each variable
    public TileBase TileBase { get { return tileBase; } }
    public Category Category { get { return category; } }
}
