using System.Collections.Generic;
using Unity.VisualScripting;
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

            // collision and physics
            TilemapCollider2D tilemapCollider2D = obj.AddComponent<TilemapCollider2D>();
            Rigidbody2D rigidbody2D = obj.AddComponent<Rigidbody2D>();
            CompositeCollider2D compositeCollider2D = obj.AddComponent<CompositeCollider2D>();

            // change rigidbody to static so it is not affected by gravity
            obj.transform.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            obj.transform.GetComponent<TilemapCollider2D>().compositeOperation = Collider2D.CompositeOperation.Merge;

            if(obj.name == "Platform" || obj.name == "Wall") { 
                // 3 = "ground" layer which is used to check if the player is able to jump
                obj.layer = 3;
            }
            else {
                // 0 = "default" layer
                obj.layer = 0;
                // this allows the player to walk through the tile while still colliding with it
                obj.transform.GetComponent<CompositeCollider2D>().isTrigger = true;
            }

            // set grid as parent
            obj.transform.parent = grid;
            
            // set tilemap's sorting order to be the same as category's
            tilemapRenderer.sortingOrder = category.SortingOrder;

            category.Tilemap = tilemap;
        }
    }
}