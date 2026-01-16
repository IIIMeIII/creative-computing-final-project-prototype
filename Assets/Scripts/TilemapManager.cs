using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapManager : Singleton<TilemapManager> {
    // all the buiding categories that need to be initialised
    [SerializeField] List<BuildingCategory> totalTilemapCategories;
    [SerializeField] Transform grid;    // parent to contain tilemaps
    private void Start() {
        CreateTilemaps();
    }

    private void CreateTilemaps() {
        // the foreach function is used to loop through elements in collection data types
        // in this case it is being used for the totalTilemapCategories list
        foreach(BuildingCategory category in totalTilemapCategories) {
            // create GameObject with the name of the tile's assigned category
            GameObject obj = new GameObject(category.name);
            // add tilemap components to the created object and store them
            Tilemap tilemap = obj.AddComponent<Tilemap>();
            TilemapRenderer tilemapRenderer = obj.AddComponent<TilemapRenderer>();
            // set grid as parent
            obj.transform.parent = grid;
            
            // set tilemap's sorting order to be the same as category's
            tilemapRenderer.sortingOrder = category.SortingOrder;

            category.Tilemap = tilemap;
        }
    }
}