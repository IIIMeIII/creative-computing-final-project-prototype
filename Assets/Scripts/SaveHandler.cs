using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SaveHandler : MonoBehaviour {
    Dictionary<string, Tilemap> tilemaps = new Dictionary<string, Tilemap>();

    //[SerializeField] BoundsInt bounds; // the border of the saved tilemap
    // will be used to store the saved tilemap in a file
    [SerializeField] string filename = "tilemapData.json";

    private void Start() {
        InitialiseTilemaps();
    }

    // get tilemaps created in the unity scene and save them in the dictionary
    private void InitialiseTilemaps() {
        // return all Tilemap objects and store them in an array
        Tilemap[] maps = FindObjectsByType<Tilemap>(FindObjectsSortMode.None);
        // loop through each tilemap in the array and add it to the dictionary
        foreach(var map in maps) {
            tilemaps.Add(map.name, map);
        }
    }

    public void Save() {
        List<TilemapData> data = new List<TilemapData>();

        // loop through tilemap dictionary
        foreach(var map in tilemaps) {
            // create new TilemapData object
            TilemapData mapData = new TilemapData();
            // assign key from dictionary to tilemap data
            mapData.key = map.Key;

            BoundsInt tilemapBounds = map.Value.cellBounds; // the border of the saved tilemap
            // store all the positions and tiles within the boundaries of the tilemap
            for(int x = tilemapBounds.xMin; x < tilemapBounds.xMax; x++) {
                for(int y = tilemapBounds.yMin; y < tilemapBounds.yMax; y++) {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    TileBase tile = map.Value.GetTile(pos);

                    // only store the tile information if it is not null and add it to the list
                    if(tile != null) {
                        TileInfo tileInfo = new TileInfo(tile, pos);
                        mapData.tiles.Add(tileInfo);
                    }
                }
            }
            // add tilemap data object to list
            data.Add(mapData); 
        }
        // save tilemap in a JSON format
        FileHandler.SaveToJSONFile<TilemapData>(data, filename);
    }

    public void Load() {
        // store JSON as list
        List<TilemapData> data = FileHandler.ReadFromJSONFile<TilemapData>(filename);

        // loop through all lists is the data variable
        foreach(var mapData in data) {
            // if a key from the dictionary does not exist, throw an error
            if(!tilemaps.ContainsKey(mapData.key)) {
                Debug.LogError("tilemap does not exist for:" + mapData.key);
                // skip loop
                continue;
            }
            // create new map and clear its tiles
            var map = tilemaps[mapData.key];
            map.ClearAllTiles();

            // only loop through tiles in map if there are more than 0 and not null
            if(mapData.tiles != null && mapData.tiles.Count > 0) {
                // set the position of the tiles in the tilemap
                foreach(var tile in mapData.tiles) {
                    map.SetTile(tile.tilePos, tile.tileBase);
                }
            }
        }
    }
}

/* 
 * [Serializable] allows objects of a class to be converted into different types for processes where the data needs to be passed around
 * so that it can be transformed back into it's original type later
*/
[Serializable]
public class TilemapData {
    public string key; // key of tilemap dictionary to be used to fetch tilemap
    public List<TileInfo> tiles = new List<TileInfo>(); // hold all tiles being used
}

[Serializable]
public class TileInfo {
    public TileBase tileBase;
    public Vector3Int tilePos; // position of tile in the tilemap

    public TileInfo(TileBase tileBase, Vector3Int tilePos) {
        this.tileBase = tileBase;
        this.tilePos = tilePos;
    }
}