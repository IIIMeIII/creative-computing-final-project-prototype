using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Category", menuName = "LevelCreation/Create Category")]
public class BuildingCategory : ScriptableObject {

    [SerializeField] int sortingOrder = 0;  // decide what tilemap will appear on top
    Tilemap tilemap;

    // getters & setters
    public Tilemap Tilemap { 
        get { 
            return tilemap; 
        }

        set {
            // set as passed in tilemap value
            tilemap = value;
        }
    }
    public int SortingOrder { get { return sortingOrder; } }
    
}