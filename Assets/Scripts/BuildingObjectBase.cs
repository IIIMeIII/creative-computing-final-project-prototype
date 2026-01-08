using UnityEngine;
using UnityEngine.Tilemaps;

// 3 properties for every buildable object
public enum Category    // what the object belongs to
{
    Wall,
    Floor,
    Obstacle
}

// enable the ability to create objects from this class in the Unity interface in the "Create" menu
[CreateAssetMenu(fileName = "Buildable", menuName = "BuildableObjects/Create Buildable")]
public class BuildingObjectBase : ScriptableObject
{
    /* 
        [SerializeField]:
        makes a private variable available for saving and makes it available it in the editor.
        The editor values take priority over script values
    */
    [SerializeField] Category category;
    [SerializeField] TileBase tileBase;

    // getters: returns private variables 
    public TileBase TileBase
    {
        get { return tileBase; } 
    }
    public Category Category 
    {
        get { return category; } 
    }
}
